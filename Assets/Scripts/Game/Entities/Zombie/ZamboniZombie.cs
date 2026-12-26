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
            if (ice != null && value)
                ice.ResetIce();
        }
    }

    [SerializeField] private Sprite iceCapSprite;

    [SerializeField] private ParticleSystem explosion;

    [SerializeField] private Material iceMaterial;
    [SerializeField] private Ice ice;
    private bool startMoving;

    [SerializeField] private AudioClip[] hitSounds;

    public int xRange;

    private bool icePrefilled;

    protected override void WaitingEvent()
    {
        CurrentMoveSpeed = 0;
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
        ice = null;
        icePrefilled = false;
    }

    protected override void Update()
    {
        if (WaitingStart || IsDead)
            return;

        if (!icePrefilled)
        {
            icePrefilled = true;
            PreFillIceToRight();
        }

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

        UpdateIce();

        Vector3Int cellPosition = GridManager.assistGrid.WorldToCell(transform.position);
        cellPosition.x += 1;
        if (cellPosition.x >= 0 && cellPosition.x <= xRange)
        {
            // 除了屋顶且第五列内都会更新冰道
            if (!(LevelManager.Instance.levelConfig.mapConfig.maps[belongMap].onRoof && cellPosition.x < 5))
                GridManager.Instance.AddIce(new Vector3Int(cellPosition.x, Row));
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

    private void PreFillIceToRight()
    {
        Vector3Int startCell = GridManager.grid.WorldToCell(transform.position);
        int maxCol = LevelManager.Instance.levelConfig.gridConfig.grids[belongMap].bottomRightCorner.y;

        for (int col = startCell.x + 1; col <= maxCol; col++)
            GridManager.Instance.AddIce(new Vector3Int(col, Row));
    }

    private void UpdateIce()
    {
        // 先判断是否获取到当前行的冰道
        if (ice == null)
        {
            // 尝试获取冰道
            if (ZombieSpawner.Instance.iceLineRenderers.TryGetValue(row, out Ice ice))
            {
                this.ice = ice;
            }
            // 否则新建一条冰道
            else
            {
                GameObject newIce = new()
                {
                    name = "Ice" + row
                };
                // 配置 LineRenderer
                LineRenderer iceLineRenderer = newIce.AddComponent<LineRenderer>();
                iceLineRenderer.textureMode = LineTextureMode.Tile;
                iceLineRenderer.material = iceMaterial;
                iceLineRenderer.startWidth = 0.8f;
                iceLineRenderer.endWidth = 0.8f;
                iceLineRenderer.sortingLayerName = "Default";
                iceLineRenderer.SetPosition(0, new Vector3(LevelManager.Instance.levelConfig.gridConfig.grids[belongMap].bottomRightCorner.y, transform.position.y - 0.27f));
                iceLineRenderer.SetPosition(1, new Vector3(transform.position.x + 0.245f, transform.position.y - 0.27f));
                // 配置 Ice 脚本组件
                Ice iceScript = newIce.AddComponent<Ice>();
                iceScript.ReturnDuration = 30f;
                iceScript.line = iceLineRenderer;
                iceScript.Row = row;
                // 生成终点物体
                GameObject iceCap = new()
                {
                    name = "IceCap"
                };
                SpriteRenderer iceCapSpriteRenderer = iceCap.AddComponent<SpriteRenderer>();
                iceCapSpriteRenderer.sprite = iceCapSprite;
                iceCapSpriteRenderer.sortingLayerName = "Default";
                iceCapSpriteRenderer.sortingOrder = 1;
                iceCap.transform.position = iceLineRenderer.GetPosition(0);
                iceCap.transform.localScale = Vector3.one * 1.1f;
                iceCap.transform.SetParent(newIce.transform);
                iceScript.iceCap = iceCap;
                ZombieSpawner.Instance.iceLineRenderers.Add(row, iceScript);
                this.ice = iceScript;
            }
        }
        // 更新冰道的位置
        else
        {
            // 如果冰道终点在冰车左面则不更新冰道
            if (ice.line.GetPosition(1).x < transform.position.x)
                return;

            // 如果在屋顶且在斜坡也不更新冰道
            if (LevelManager.Instance.levelConfig.mapConfig.maps[belongMap].onRoof && transform.position.x < 1.33f)
                return;

            ice.ReturnDuration = 30f;
            ice.line.SetPosition(1, new Vector3(transform.position.x + 0.36f, transform.position.y - 0.27f, 0));
            ice.iceCap.transform.position = new Vector3(transform.position.x + 0.386f, transform.position.y - 0.27f);
        }
    }

    protected override void TakeDamageEvent(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        if (IsDead) return;

        damage = (int)(damage / defense.GetValue());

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
