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

    protected override void OnEnable()
    {
        base.OnEnable();
        readyEffect = false;
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle() { }

    public void FrozenZombie()
    {
        if (shroom.IsSleeping || readyEffect)
            return;

        readyEffect = true;
        GameObject boomParticle = ParticlePool.Instance.GetFromPool("SnowParticle");
        boomParticle.transform.position = transform.position;
        CameraEvents.Instance.ColorScreen(iceColor);

        affectedZombies.Clear();
        affectedZombies.AddRange(FindObjectsOfType<BaseZombie>());

        foreach (var zombie in affectedZombies)
        {
            if (zombie == null || LayerMask.LayerToName(zombie.gameObject.layer) != "Zombie")
                continue;

            if (!zombie.GetComponent<Collider2D>().enabled)
                continue;

            zombie.OnDebuffGetter = null; 

            if (Elite)
                zombie.OnDebuffGetter += zombie.TryPoisoning;

            if (zombie.flyable)
                zombie.OnDebuffGetter += zombie.TrySlowed;
            else
            {
                zombie.OnDebuffGetter += zombie.TryFrozen;
                if (zombie is not BossDriver)
                    zombie.TakeDamage(null, 20, zombie.transform.position + new Vector3(0.1f, 0, 0));
            }

            // ´¥·¢ÊÂ¼þ
            zombie.OnDebuffGetter?.Invoke(true);
            zombie.HotLayers = 0;

            zombie.OnDebuffGetter = null;

            if (radiance)
                Util.SpawnSun(ObjectManager.Instance.sun, zombie.transform.position, 5);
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

        GridManager.Instance.UpdatePlantGrid(cellPosition, false, null);

        affectedZombies.Clear();
        if (baseGroundPlant != null)
            baseGroundPlant.RemoveFromBaseGroundPlant();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public override void InstantDead()
    {
        if (shroom.IsSleeping)
        {
            GridManager.Instance.UpdatePlantGrid(cellPosition, false, null);
            if (baseGroundPlant != null)
                baseGroundPlant.RemoveFromBaseGroundPlant();
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
        else
            FrozenZombie();
    }
}
