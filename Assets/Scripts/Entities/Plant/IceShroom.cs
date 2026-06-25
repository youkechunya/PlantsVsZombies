using System.Collections.Generic;
using UnityEngine;

public class IceShroom : BasePlant
{
    private readonly List<BaseZombie> affectedZombies = new();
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
        if (shroom.IsSleeping)
            return;
        if (readyEffect)
        {
            return;
        }
        readyEffect = true;
        GameObject boomParticle = ParticlePool.Instance.GetFromPool("SnowParticle");
        boomParticle.transform.position = transform.position;
        CameraEvents.Instance.ColorScreen(iceColor);

        // 初始获取所有僵尸
        affectedZombies.Clear();
        affectedZombies.AddRange(FindObjectsOfType<BaseZombie>());

        // 应用减速效果
        foreach (var zombie in affectedZombies)
        {
            if (LayerMask.LayerToName(zombie.gameObject.layer) != "Zombie")
                continue;

            if (zombie != null)
            {
                if (Elite)
                {
                    zombie.OnDebuffGetter += zombie.TryPoisoning;
                }
                if (zombie.flyable)
                {
                    zombie.OnDebuffGetter += zombie.TrySlowed;
                }
                else
                {
                    zombie.OnDebuffGetter += zombie.TryFrozen;
                    zombie.TakeDamage(null, 20, zombie.transform.position + new Vector3(0.1f, 0, 0));
                }
                OnDebuffGetter?.Invoke(true);
                zombie.HotLayers = 0;

                if (radiance)
                    Util.SpawnSun(ObjectManager.Instance.sun, zombie.transform.position, 5);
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
