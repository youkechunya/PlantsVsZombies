using DG.Tweening;
using System.Collections;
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
        MaxHealth = baseMaxHealth;
        criticalHP1 = MaxHealth * 2 / 3;
        criticalHP2 = MaxHealth / 3;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (spriteList.Count == 0)
        {
            Debug.LogError("图片未加载！！！");
            return;
        }
        spriteList[0].sprite = originAppearance;
        Health = MaxHealth;
        currentTime = getExpDuration;
        OnHealthChanged();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.GetComponent<BaseZombie>() != null)
            animator.SetBool("BeAttacking", true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<BaseZombie>() != null)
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
            Debug.LogError("图片未加载！！！");
            return;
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
        if (this is not TallNut && this is not Pumpkin)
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
        yield return new WaitForSeconds(0.5f);

        // 获取范围内的僵尸
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 0.32f, enemyLayer);

        if (colliders == null || colliders.Length == 0)
        {
            base.DeadEvent(attacker);
        }
        else
        {
            // 找到最近的僵尸
            GameObject nearestZombie = GetNearestZombie(colliders);

            if (nearestZombie != null)
            {
                // 跳跃到最近的僵尸
                Vector2 jumpPos = nearestZombie.transform.position;
                jumpPos.y += 1.5f;
                transform.DOMove(jumpPos, 0.4f);
                yield return new WaitForSeconds(0.6f);
                jumpPos.y -= 1.5f;
                transform.DOMove(jumpPos, 0.2f);
                AudioManager.Instance.sfxPool.PlaySFX("gargantuar_thump");

                foreach (Collider2D collider in colliders)
                {
                    collider.GetComponent<BaseZombie>().InstantDead();
                }
                yield return new WaitForSeconds(0.8f);
                base.DeadEvent(attacker);
            }
        }
    }

    private GameObject GetNearestZombie(Collider2D[] colliders)
    {
        float minDistance = Mathf.Infinity;
        GameObject nearest = null;

        foreach (var coll in colliders)
        {
            if (coll == null) continue;

            float distance = Vector2.Distance(transform.position, coll.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = coll.gameObject;
            }
        }

        return nearest;
    }
}
