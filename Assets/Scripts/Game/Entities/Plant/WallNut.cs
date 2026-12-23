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

    protected bool beAttack;
    protected float speedRecoverInterval = 1f;
    protected float speedRecoverTimer;
    protected AttributeModifier beAttackSpeed;

    protected override void Awake()
    {
        base.Awake();
        maxHealth.ResetValue();
        criticalHP1 = (int)maxHealth.GetValue() * 2 / 3;
        criticalHP2 = (int)maxHealth.GetValue() / 3;
        beAttackSpeed = new(0, ModifierType.Mutiple, null);
    }

    protected override void Update()
    {
        base.Update();

        if (!beAttack)
            return;

        if (speedRecoverTimer > 0f)
        {
            speedRecoverTimer -= Time.deltaTime;
            return;
        }

        beAttack = false;
        masterSpeed.RemoveModifier(beAttackSpeed);
        UpdateSpeed();
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        if (spriteList.Count == 0)
        {
            CacheRenderers();
        }
        spriteList[0].sprite = originAppearance;
        Health = (int)maxHealth.GetValue();
        OnHealthChanged();
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle() { }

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

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        speedRecoverTimer = speedRecoverInterval;
        if (!beAttack)
        {
            beAttack = true;
            masterSpeed.AddModifier(beAttackSpeed);
            UpdateSpeed();
        }
        base.TakeDamage(attacker, damage, hitPoint, damageType);
    }


    protected override void DeadEvent(GameObject attacker)
    {
        masterSpeed.ResetValue();
        UpdateSpeed();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public void Attack()
    {
        GameObject boom = ObjectPool.Instance.GetFromPool("BoomTrigger");
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(0.3f, gameObject, enemyLayer, new HashSet<int> { row }, damageType: DamageType.Physics, radiance: false);
    }
}
