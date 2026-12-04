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

                xRange = LevelManager.Instance.levelConfig.gridConfig.grids[belongMap].bottomRightCorner.y;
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

    [SerializeField] private Sprite iceCapSprite;

    private void IceGenerator()
    {
        if (!beDestroyByJalapeno && IsDead)
        {
            LineRenderer existIce = ZombieSpawner.Instance.GetIceLine(Row);
            if (existIce == null)
            {
                GameObject obj = new()
                {
                    name = "Ice" + row
                };
                Ice ice = obj.AddComponent<Ice>();
                ice.ReturnDuration = 30f;
                ice.Row = Row;
                LineRenderer newIce = obj.AddComponent<LineRenderer>();
                ice.line = newIce;
                newIce.textureMode = LineTextureMode.Tile;
                newIce.material = iceMaterial;
                newIce.startWidth = 0.8f;
                newIce.endWidth = 0.8f;
                newIce.SetPosition(0, new Vector3(transform.position.x + 0.245f, transform.position.y - 0.27f));
                newIce.SetPosition(1, new Vector3(LevelManager.Instance.levelConfig.gridConfig.grids[belongMap].bottomRightCorner.y, transform.position.y - 0.27f));
                GameObject iceCap = new()
                {
                    name = "IceCap"
                };
                SpriteRenderer iceCapSpriteRenderer = iceCap.AddComponent<SpriteRenderer>();
                iceCapSpriteRenderer.sprite = iceCapSprite;
                iceCapSpriteRenderer.sortingOrder = 1;
                iceCap.transform.position = newIce.GetPosition(0);
                iceCap.transform.localScale = Vector3.one * 1.1f;
                iceCap.transform.SetParent(newIce.transform);
                ice.iceCap = iceCap;
                ZombieSpawner.Instance.iceLineRenderers[Row] = ice;
            }
            else
            {
                Vector3 currentEndPos = existIce.GetPosition(0);
                Vector3 newEndPos = new(transform.position.x + 0.245f, transform.position.y - 0.27f);

                if (currentEndPos.x > newEndPos.x)
                {
                    existIce.SetPosition(0, newEndPos);
                }
                Ice ice = existIce.GetComponent<Ice>();
                ice.ReturnDuration = 30f;
                ice.iceCap.transform.position = newEndPos;
            }
        }
    }

    [SerializeField] private ParticleSystem explosion;

    [SerializeField] private Material iceMaterial;
    [SerializeField] private LineRenderer ice;
    private bool startMoving;

    [SerializeField] private AudioClip[] hitSounds;

    public int xRange;

    protected override void WaitingEvent()
    {
        CurrentMoveSpeed = 0;
        ice.SetPosition(0, new Vector3(0, 0, 0));
        ice.SetPosition(1, new Vector3(0, 0, 0));
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        // 重置标记
        beDestroyByJalapeno = false;
        caltrop = false;
        startMoving = false;
        CurrentMoveSpeed = baseMoveSpeed;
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
        if (WaitingStart || IsDead)
            return;

        if ((LevelManager.Instance.levelConfig.mapConfig.maps[belongMap].onRoof) && !needTurnRowAnimation)
        {
            float y = Util.CalculateRoofYOffset(transform.position.x, Row, roofExtraOffset);
            transform.position = new(transform.position.x, y);
        }

        if (transform.position.x > 2)
            CurrentMoveSpeed = baseMoveSpeed;
        else if (transform.position.x > 0.35f)
            CurrentMoveSpeed = baseMoveSpeed * 3 / 4;
        else
            CurrentMoveSpeed = baseMoveSpeed * 2 / 5;
        transform.position += CurrentMoveSpeed * Time.deltaTime * -transform.right;

        if (!(LevelManager.Instance.levelConfig.mapConfig.maps[belongMap].onRoof && transform.position.x < 1.33f))
            ice.SetPosition(1, new Vector3(transform.position.x, transform.position.y - 0.27f, 0));

        Vector3Int cellPosition = GridManager.grid.WorldToCell(transform.position);
        if (cellPosition.x >= 0 && cellPosition.x <= xRange)
        {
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
                    plant.TakeDamage(null, (int)plant.maxHealth.GetValue(), transform.position, DamageType.Physics);
                    TakeDamage(null, (int)maxHealth.GetValue(), transform.position, DamageType.Physics);
                    return;
                }
                else
                {
                    plant.TakeDamage(gameObject, (int)plant.maxHealth.GetValue(), transform.position, DamageType.Physics);
                }
            }
        }
    }

    protected override void TakeDamageEvent(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        if (IsDead) return;

        if (getArmor)
            damage = (int)(damage / 1.5f);
        damage = (int)(damage / defense.GetValue());
        if (fragile)
            damage *= 2;

        int randomSound = Random.Range(0, hitSounds.Length);
        AudioManager.Instance.sfxPool.PlaySFX(hitSounds[randomSound].name);

        // 对波长的影响
        if (spawner != null)
        {
            if (belongingWave == spawner.Wave)
            {
                int lostWaveHP = Mathf.Min(damage, Health);
                spawner.DeductCurrentWaveHP(lostWaveHP);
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
        GameObject explosion = ObjectPool.Instance.GetFromPool(this.explosion.name);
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
