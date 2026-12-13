using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Squash : BasePlant, IAttackableCharacter
{
    private Collider2D coll;
    private bool attackTrigger;
    private float resurrectPercent = 0;
    protected float jumpOffset;

    /// <summary>
    /// 盒子检测的复用缓冲，避免每次分配
    /// </summary>
    private readonly Collider2D[] detectBuffer = new Collider2D[16];

    [field: SerializeField]
    public DamageModifier DamageModifier { get; set; }

    protected override void Awake()
    {
        base.Awake();
        coll = GetComponent<Collider2D>();
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        attackTrigger = false;
        coll.enabled = true;
        IsInvincible = false;
    }

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {
        if (attackTrigger)
            return;

        BaseCharacter character = FindTargetInBox();

        if (character == null)
            return;

        // Row 为 -1 的（比如僵王）不分行，直接砸
        if (character.Row == -1)
        {
            Jump(character);
            return;
        }

        if (Row != character.Row)
            return;

        Jump(character);
    }

    /// <summary>
    /// 盒子检测：以自身为中心，向右 1.2、向左 0.5 的范围
    /// </summary>
    private BaseCharacter FindTargetInBox()
    {
        Vector2 center = new(transform.position.x + 0.35f, transform.position.y);
        Vector2 size = new(1.7f, 0.8f);

        int count = Physics2D.OverlapBoxNonAlloc(center, size, 0f, detectBuffer, enemyLayer);

        BaseCharacter nearest = null;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider2D hit = detectBuffer[i];

            if (hit == null)
                continue;

            if (!hit.TryGetComponent(out BaseCharacter character))
                continue;

            if (character.IsDead)
                continue;

            if (character.flying)
                continue;

            // 只认同一行的，或者不分行的
            if (character.Row != -1 && character.Row != Row)
                continue;

            float distance = Mathf.Abs(character.transform.position.x - transform.position.x);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = character;
            }
        }

        return nearest;
    }

    protected void Jump(BaseCharacter character)
    {
        if (attackTrigger)
            return;

        
        if (!character.TryGetComponent<Collider2D>(out var collider))
            return;

        movable = false;
        attackTrigger = true;
        IsInvincible = true;
        StartCoroutine(Jump(collider));
    }

    private IEnumerator Jump(Collider2D collider)
    {
        Vector2 direction = (collider.transform.position - transform.position).normalized;

        if (collider.TryGetComponent(out BaseCharacter character))
        {
            if (character.mainPoint != null)
            {
                jumpOffset = character.mainPoint.transform.position.x - transform.position.x - 0.1f;
            }
            else
            {
                jumpOffset = character.transform.position.x - transform.position.x - 0.1f;
            }
        }

        int randomSound = Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX($"squash_hmm{randomSound}");
        if (direction.x < 0)
            animator.SetTrigger("SeeLeft");
        else
            animator.SetTrigger("SeeRight");
        yield return new WaitForSeconds(1f);
        coll.enabled = false;
        yield return new WaitForSeconds(0.3f);
        animator.SetTrigger("Down");
        Vector3 downPos = transform.position;
        downPos.y -= 1f;
        transform.DOMove(downPos, 0.05f).OnComplete(() =>
        {
            if (GridManager.Instance.CheckGrid(CellPosition) == MapCellType.Pool)
            {
                GameObject splash = ObjectPool.Instance.GetFromPool("Splash");
                splash.transform.position = downPos + new Vector3(0, -0.2f);
                AudioManager.Instance.sfxPool.PlaySFX("zombie_entering_water");
                ReturnPool();
            }
            else
            {
                ScreenShake.Instance.Shake(0.1f, 0.15f);
                AudioManager.Instance.sfxPool.PlaySFX("gargantuar_thump");
            }
        }).SetLink(gameObject);
    }

    protected void JumpAnimation()
    {
        Vector2 jumpPos = transform.position;
        jumpPos += new Vector2(jumpOffset, 1f);
        transform.DOMove(jumpPos, 0.1f).SetLink(gameObject);
    }

    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.3f, enemyLayer);
        List<DamageableObject> hitObjects = new();
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<DamageableObject>(out var damageableObject))
                if (damageableObject.Row == Row)
                    hitObjects.Add(damageableObject);
        }
        foreach (var hitObject in hitObjects)
        {
            if (hitObject is BaseCharacter character && character.Health <= 1800)
                character.InstantDead(gameObject);
            else
                hitObject.TakeDamage(gameObject, 1800, transform.position, DamageType.Physics);
        }
    }

    public void ReturnPool()
    {
        if (baseGroundPlant != null)
        {
            baseGroundPlant.RemoveFromBaseGroundPlant();
        }
        // 停止当前所有协程
        StopAllCoroutines();

        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && CellPosition != null)
        {
            GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
        if (baseGroundPlant != null)
            baseGroundPlant.RemoveFromBaseGroundPlant();

        float percent = Random.Range(0.0f, 100.0f);
        if (percent < resurrectPercent)
        {
            if (GridManager.Instance.PlantPlaceable(this, CellPosition, true))
            {
                GameObject plant = ObjectPool.Instance.GetFromPool(name);
                Util.DirectPlacement(plant, LevelManager.Instance.levelConfig, CellPosition);
            }
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            resurrectPercent = 75f;
            return;
        }
        if (upgradeCount == 0)
        {
            resurrectPercent = 0f;
        }
        else if (upgradeCount == 1)
        {
            resurrectPercent = 30f;
        }
    }
}
