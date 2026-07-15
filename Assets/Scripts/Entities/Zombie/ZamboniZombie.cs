using System.Collections;
using UnityEngine;

public class ZamboniZombie : BaseZombie
{
    [SerializeField] private SpriteRenderer zamboniUpRenderer;
    [SerializeField] private SpriteRenderer zamboniDownRenderer;

    /// <summary>
    /// 车顶
    /// </summary>
    [SerializeField] private Sprite[] zamboniUp;
    /// <summary>
    /// 车底
    /// </summary>
    [SerializeField] private Sprite[] zamboniDown;

    private readonly float baseMoveSpeed = 0.25f;
    [SerializeField] private float currentMoveSpeed;
    public float CurrentMoveSpeed
    {
        get => currentMoveSpeed;
        set
        {
            currentMoveSpeed = value;
            if (currentMoveSpeed != 0 && !WaitingStart && !startMoving)
            {
                startMoving = true;
                AudioManager.Instance.sfxPool.PlaySFX("zamboni");

                switch (LevelManager.Instance.levelConfig.mapType)
                {
                    case MapType.FrontyardDay:
                    case MapType.FrontyardNight:
                        xRange = new Vector2(-6, 2);
                        yRange = new Vector2(-3, 1);
                        break;
                    case MapType.BackyardDay:
                    case MapType.BackyardNight:
                        xRange = new Vector2(-6, 2);
                        yRange = new Vector2(-3, 2);
                        break;
                    case MapType.RoofDay:
                    case MapType.RoofNight:
                        xRange = new Vector2(-6, 2);
                        yRange = new Vector2(-3, 1);
                        break;
                }
            }
        }
    }

    public bool caltrop;
    [SerializeField] private bool beDestroyByJalapeno;
    public bool BeDestroyByJalapeno
    {
        get { return beDestroyByJalapeno; }
        set
        {
            beDestroyByJalapeno = value;
            IceGenerator();
        }
    }

    private void IceGenerator()
    {
        if (!beDestroyByJalapeno && IsDead)
        {
            LineRenderer existIce = LevelManager.Instance.GetIceLine(row);
            if (existIce == null)
            {
                GameObject obj = new();
                Ice ice = obj.AddComponent<Ice>();
                ice.returnDuration = 30f;
                ice.ResetTime();
                ice.row = row;
                ice.bobsled = bobsled;
                ice.spawner = spawner;
                LineRenderer newIce = obj.AddComponent<LineRenderer>();
                ice.line = newIce;
                newIce.textureMode = LineTextureMode.Tile;
                newIce.material = iceMaterial;
                newIce.startWidth = 0.8f;
                newIce.endWidth = 0.8f;
                newIce.SetPosition(0, new Vector3(transform.position.x + 0.245f, transform.position.y - 0.27f));
                newIce.SetPosition(1, new Vector3(7, transform.position.y - 0.27f));
                LevelManager.Instance.iceLineRenderers[row] = obj;
            }
            else
            {
                Vector3 currentEndPos = existIce.GetPosition(0);
                Vector3 newEndPos = new(transform.position.x + 0.245f, transform.position.y - 0.27f);

                if (currentEndPos.x > newEndPos.x)
                {
                    existIce.SetPosition(0, newEndPos);
                }
                existIce.GetComponent<Ice>().ResetTime();
            }
        }
    }

    [SerializeField] private ParticleSystem explosion;

    [SerializeField] private Material iceMaterial;
    [SerializeField] private LineRenderer ice;
    private bool startMoving;

    [SerializeField] private AudioClip[] hitSounds;

    public Vector2 xRange;
    public Vector2 yRange;

    [SerializeField] private GameObject bobsled;

    private Coroutine deadCoroutine;

    protected override void WaitingEvent()
    {
        CurrentMoveSpeed = 0;
        ice.SetPosition(0, new Vector3(0, 0, 0));
        ice.SetPosition(1, new Vector3(0, 0, 0));
    }

    protected override void Initialized()
    {
        // 重置标记
        charred = false;
        beDestroyByJalapeno = false;
        IsDead = false;
        Elite = false;
        caltrop = false;
        controllable = false;
        startMoving = false;
        gameObject.layer = Util.GetFirstLayerIndex(Util.ZOMBIE_LAYER);
        tag = Util.ZOMBIE_TAG;
        enemyLayer = Util.PLANT_LAYER;
        transform.rotation = Quaternion.Euler(0, 0, 0);
        UpdateColor(new Color(1, 1, 1, 1));
        CurrentMoveSpeed = baseMoveSpeed;
        currentDetectRange = baseDetectRange;
        detectedBoxSize = new Vector3(currentDetectRange, 3f);
        UpdateZamboniAppearance(0);

        GameObject obj = new();
        ice = obj.AddComponent<LineRenderer>();
        ice.textureMode = LineTextureMode.Tile;
        ice.material = iceMaterial;
        ice.startWidth = 0.8f;
        ice.endWidth = 0.8f;
        ice.sortingLayerName = "Character";
        ice.SetPosition(0, new Vector3(transform.position.x + 0.245f, transform.position.y - 0.27f));
        ice.SetPosition(1, new Vector3(transform.position.x + 0.245f, transform.position.y - 0.27f));
    }

    protected override void Update()
    {
        healthBar.SetActive(GlobalManager.Instance.showHealthBar);
        if (WaitingStart || IsDead)
            return;

        if (LevelManager.Instance.levelConfig.mapType == MapType.RoofDay && !needTurnRowAnimation)
        {
            float y = Util.CalculateRoofYOffset(transform.position.x, row, roofExtraOffset);
            transform.position = new(transform.position.x, y);
        }

        if (transform.position.x > 2)
            CurrentMoveSpeed = baseMoveSpeed;
        else if (transform.position.x > 0.35f)
            CurrentMoveSpeed = baseMoveSpeed * 3 / 4;
        else
            CurrentMoveSpeed = baseMoveSpeed * 2 / 5;
        transform.position += CurrentMoveSpeed * Time.deltaTime * -transform.right;
        ice.SetPosition(1, new Vector3(transform.position.x, transform.position.y - 0.27f, 0));

        Vector3Int cellPosition = GridManager.grid.WorldToCell(transform.position);
        if (cellPosition.x >= xRange.x && cellPosition.x <= xRange.y)
        {
            cellPosition.x += 1;
            cellPosition.x = Mathf.Clamp(cellPosition.x, (int)xRange.x, (int)xRange.y);
            GridManager.Instance.AddIce(cellPosition);
        }

        RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, false);
        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent(out BasePlant plant))
            {
                if (plant is Caltrop)
                {
                    caltrop = true;
                    plant.TakeDamage(null, (int)plant.maxHealth.GetValue(), transform.position);
                    TakeDamage(null, (int)maxHealth.GetValue(), transform.position);
                    return;
                }
                else
                {
                    plant.TakeDamage(gameObject, (int)plant.maxHealth.GetValue(), transform.position);
                }
            }
        }
    }

    protected override void TakeDamageEvent(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        if (IsDead) return;

        if (getArmor)
            damage = (int)(damage / 1.5f);
        damage = (int)(damage / defence);
        if (Fragile)
            damage *= 2;

        OnDebuffGetter?.Invoke(true);
        OnDebuffGetter = null;

        int randomSound = Random.Range(0, hitSounds.Length);
        AudioManager.Instance.sfxPool.PlaySFX(hitSounds[randomSound].name);

        // 对波长的影响
        if (spawner != null)
        {
            if (belongingWave == spawner.wave)
            {
                spawner.currentWaveHP -= Mathf.Min(damage, Health);
            }
        }
        Health -= damage;
        // 如果是僵尸没有被灰烬秒杀且未断手
        if (!charred && !lossArm)
        {
            // 如果血量小于断手血量（把断手血量当成第一个临界值）
            if (Health <= lossArmHP)
            {
                UpdateZamboniAppearance(1);
            }
        }
        // 如果血量小于死亡血量（把断手血量当成第二个临界值，此时不是死亡血量）
        if (Health <= deadHP)
        {
            UpdateZamboniAppearance(2);
        }
        if (Health <= 0)
        {
            // 触发死亡
            Dead(attacker);
            IceGenerator();
            return;
        }
        charred = false;
        beDestroyByJalapeno = false;
    }

    protected override void DeadEvent()
    {
        if (deadCoroutine != null)
            StopCoroutine(deadCoroutine);
        deadCoroutine = StartCoroutine(DeadIEnumerator());
    }

    private IEnumerator DeadIEnumerator()
    {
        IsDead = true;
        ice.SetPosition(0, new Vector3(transform.position.x + 0.245f, transform.position.y - 0.27f));
        ice.SetPosition(1, new Vector3(transform.position.x + 0.245f, transform.position.y - 0.27f));
        currentMoveSpeed = 0;
        // 如果是被地刺等击杀
        if (caltrop)
        {
            animator.SetTrigger("TrapDead");
        }
        // 如果是被正常击杀 
        else if (!charred)
        {
            animator.SetTrigger("Dead");
        }
        // 如果是被灰烬烧死
        else
        {
            animator.SetTrigger("BeCharred");
            yield return new WaitForSeconds(3f);
            LastZombieDieEvent?.Invoke(gameObject);
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
        Destroy(ice);
    }

    public void Explosion()
    {
        GameObject explosion = ParticlePool.Instance.GetFromPool(this.explosion.name);
        explosion.transform.position = transform.position;
        AudioManager.Instance.sfxPool.PlaySFX("explosion");
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void UpdateZamboniAppearance(int index)
    {
        zamboniUpRenderer.sprite = zamboniUp[index];
        zamboniDownRenderer.sprite = zamboniDown[index];
    }
}
