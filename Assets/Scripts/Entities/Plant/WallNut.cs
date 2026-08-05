using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallNut : BasePlant
{
    [Header("三种外观")]
    [SerializeField] protected Sprite originAppearance;
    [SerializeField] protected Sprite criticalAppearance1;
    [SerializeField] protected Sprite criticalAppearance2;
    protected int criticalHP1;
    protected int criticalHP2;

    /// <summary>
    /// 每次获得经验的时间
    /// </summary>
    protected float getExpDuration = 1f;
    protected int expGetPerTime = 1;
    protected float currentTime = 0f;

    protected override void Awake()
    {
        base.Awake();
        maxHealth.ResetValue();
        criticalHP1 = (int)maxHealth.GetValue() * 2 / 3;
        criticalHP2 = (int)maxHealth.GetValue() / 3;
    }

    protected override void Initialized()
    {
        if (spriteList.Count == 0)
        {
            CacheRenderers();
        }
        spriteList[0].sprite = originAppearance;
        Health = (int)maxHealth.GetValue();
        currentTime = getExpDuration;
        OnHealthChanged();
        base.Initialized();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.GetComponent<BaseZombie>() != null)
            if (Util.HasParameter(animator, "BeAttacking"))
            animator.SetBool("BeAttacking", true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<BaseZombie>() != null)
            if (Util.HasParameter(animator, "BeAttacking"))
                animator.SetBool("BeAttacking", false);
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle()
    {
        if (currentTime > 0f)
        {
            currentTime -= Time.deltaTime;
            return;
        }
        veterancySystem.Experiment += expGetPerTime;
        currentTime = getExpDuration;
    }

    protected override void OnHealthChanged()
    {
        if (spriteList.Count == 0)
        {
            CacheRenderers();
        }
        if (Health <= criticalHP2)
        {
            spriteList[0].sprite = criticalAppearance2;
        }
        else if (Health <= criticalHP1)
        {
            spriteList[0].sprite = criticalAppearance1;
        }
        else
        {
            spriteList[0].sprite = originAppearance;
        }
    }

    /// <summary>
    /// 资历提升的普通变化
    /// </summary>
    protected override void ProperityUpgrade()
    {
        defence *= 1.2f;
        OnHealthChanged();
    }

    protected override void DeadEvent(GameObject attacker)
    {
        if (this is not TallNut && this is not Pumpkin && this is not Garlic)
        {
            if (Elite)
            {
                IsInvincible = true;
                StartCoroutine(DeadIEnumerator(attacker));
            }
            else
            {
                base.DeadEvent(attacker);
            }
        }
        else
        {
            base.DeadEvent(attacker);
        }
    }

    IEnumerator DeadIEnumerator(GameObject attacker)
    {
        yield return new WaitForSeconds(0.25f);
        // 获取范围内的僵尸
        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, 1.2f, enemyLayer);

        if (hit.collider == null)
        {
            hit = Physics2D.Raycast(transform.position, -transform.right, 0.5f, enemyLayer);
            if (hit.collider == null)
            {
                base.DeadEvent(attacker);
                yield break;
            }
        }

        if (!hit.collider.TryGetComponent(out BaseCharacter character))
        {
            base.DeadEvent(attacker);
            yield break;
        }

        if (character.IsDead)
        {
            base.DeadEvent(attacker);
            yield break;
        }

        if (row != character.row)
        {
            base.DeadEvent(attacker);
            yield break;
        }

        movable = false;
        IsInvincible = true;

        float offset = hit.collider.transform.position.x - transform.position.x + 0.1f;

        BaseZombie zombieType = hit.collider.GetComponent<BaseZombie>();
        if (zombieType is DolphinriderZombie)
            offset += -1.7f;
        else if (zombieType is BobsledZombie)
            offset += 0.6f;
        else if (zombieType is FootballZombie)
            offset += 0.45f;
        else if (zombieType is JackboxZombie)
            offset += 0.4f;

        yield return new WaitForSeconds(1.26f / masterSpeed.GetValue());
        Vector2 jumpPos = transform.position;
        jumpPos.x += offset - 0.7f;
        jumpPos.y += 1f;
        transform.DOMove(jumpPos, 0.1f);
        yield return new WaitForSeconds(0.4f / masterSpeed.GetValue());
        jumpPos.y -= 1.2f;
        transform.DOMove(jumpPos, 0.1f).OnComplete(() =>
        {
            Attack();
            AudioManager.Instance.sfxPool.PlaySFX("gargantuar_thump");
            base.DeadEvent(attacker);
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        });
    }

    public void Attack()
    {
        GameObject boom = ObjectPool.Instance.GetFromPool("BoomTrigger");
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(0.3f, gameObject, enemyLayer, new HashSet<int> { row }, damageType: DamageType.Physics, radiance: false);
    }
}
