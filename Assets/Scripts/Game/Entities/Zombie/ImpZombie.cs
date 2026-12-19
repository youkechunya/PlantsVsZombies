using UnityEngine;

public class ImpZombie : BaseZombie
{
    public GargantuarZombie gargantuar;

    /// <summary>
    /// 抛飞状态最长持续时间，防止落地事件丢失导致永远 flying
    /// </summary>
    private const float MaxFlyTime = 1.5f;
    private float flyTimer;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        animator.SetBool("Moving", true);
        animator.SetBool("BeThrowed", false);
        flying = false;
        flyTimer = 0f;
    }

    protected override void Update()
    {
        base.Update();

        if (!flying)
        {
            flyTimer = 0f;
            return;
        }

        flyTimer += Time.deltaTime;

        // 落地动画事件没播到的话，这里兜底清掉
        if (flyTimer >= MaxFlyTime)
        {
            flying = false;
            flyTimer = 0f;
        }
    }

    protected override void DeadEvent()
    {
        base.DeadEvent();
        if (gargantuar != null && gargantuar.gameObject.activeInHierarchy)
            gargantuar.Frenzied();
    }

    public void Laugh()
    {
        int random = Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX($"imp{random}");
        flying = true;
        flyTimer = 0f;
    }

    public void EndFly()
    {
        flying = false;
        flyTimer = 0f;
    }

    public void BeThrowed() => animator.SetBool("BeThrowed", true);

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        if (flying && damageType != DamageType.True)
            return;

        base.TakeDamage(attacker, damage, hitPoint, damageType);
    }
}
