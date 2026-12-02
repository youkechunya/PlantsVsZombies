using System.Collections.Generic;
using UnityEngine;

public class IceShroom : BasePlant
{
    private readonly List<BaseZombie> affectedZombies = new();
    private readonly List<BossBall> bossBalls = new();
    [SerializeField] private Color iceColor;

    private BaseShroom shroom;

    private bool readyEffect;

    protected override void Awake()
    {
        base.Awake();
        shroom = GetComponent<BaseShroom>();
        IsInvincible = true;
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        readyEffect = false;
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle() { }

    public void FrozenZombie()
    {
        if (shroom.IsSleeping || readyEffect)
            return;

        readyEffect = true;

        try
        {
            GameObject boomParticle = ObjectPool.Instance.GetFromPool("SnowParticle");
            boomParticle.transform.position = transform.position;
            CameraEvents.Instance.ColorScreen(iceColor);
        }
        finally
        {
            affectedZombies.Clear();
            affectedZombies.AddRange(FindObjectsOfType<BaseZombie>());

            foreach (var zombie in affectedZombies)
            {
                if (zombie == null || LayerMask.LayerToName(zombie.gameObject.layer) != "Zombie")
                    continue;

                if (!zombie.GetComponent<Collider2D>().enabled)
                    continue;

                if (Elite)
                    zombie.buffManager.AddBuff(BuffType.Poison, this);

                if (zombie.flying)
                    zombie.buffManager.AddBuff(BuffType.Cold, this);
                else
                {
                    zombie.buffManager.AddBuff(BuffType.Frozen, this);
                    if (zombie is not BossDriver)
                        zombie.TakeDamage(null, 20, zombie.transform.position + new Vector3(0.1f, 0, 0), DamageType.Physics);
                }

                if (radiance)
                    Util.SpawnSunOrBrain(ObjectName.Sun, zombie.transform.position, 5);
            }

            bossBalls.Clear();
            bossBalls.AddRange(FindObjectsOfType<BossBall>());
            foreach (var ball in bossBalls)
            {
                if (ball.isFireBall)
                {
                    ball.Eliminate();
                }
            }

            affectedZombies.Clear();
            if (baseGroundPlant != null)
                baseGroundPlant.RemoveFromBaseGroundPlant();
            GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
    }
    protected override void Dead(GameObject attacker)
    {
        if (shroom.IsSleeping)
        {
            DirectDead();
            return;
        }
        base.Dead(attacker);
    }

    public override void InstantDead(GameObject attacker)
    {
        if (shroom.IsSleeping || readyEffect)
        {
            DirectDead();
            return;
        }

        FrozenZombie();
    }

    protected void DirectDead()
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (baseGroundPlant != null)
        {
            baseGroundPlant.RemoveFromBaseGroundPlant();
        }
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
