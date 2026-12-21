using System.Collections.Generic;
using UnityEngine;

public abstract class FumePlant : AttackerPlant
{
    [SerializeField] protected ParticleSystem[] particles;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        ParticleManage(false);
    }

    public override void ReturnToPool()
    {
        ParticleManage(false);
        base.ReturnToPool();
    }

    protected override bool Detected(Vector2 dir)
    {
        var enemyCount = detector.DetectInBox(
            new DetectParams(
                transform.position, transform.right, detectedRange, row, enemyLayer, false, DivingDetect, AntiAirAndGround)
            , detectedListCache);

        detectedListCache.RemoveAll(c => c == null || c is BaseConstruction);
        return enemyCount != 0;
    }

    /// <summary>
    /// 喷雾植物不生成子弹
    /// </summary>
    protected override void SpawnProjectile() { }

    /// <summary>
    /// 攻击触发：开粒子 + 检测 + 伤害
    /// </summary>
    protected override void OnAttackTriggered()
    {
        ParticleManage(true);
        ExecuteFumeDamage();
    }

    /// <summary>
    /// 执行范围伤害（流程通用，形状由子类提供）
    /// </summary>
    protected virtual void ExecuteFumeDamage()
    {
        List<BaseCharacter> targets = detectedListCache;
        if (targets == null || targets.Count == 0) return;

        foreach (var target in targets)
        {
            if (target == null) continue;
            if (target is BaseConstruction) continue;
            OnHitZombie(target);
        }
    }

    /// <summary>
    /// 命中单个僵尸的处理（伤害 + buff）
    /// </summary>
    protected virtual void OnHitZombie(BaseCharacter character)
    {
        character.TakeDamage(gameObject, (int)attack.GetValue(), transform.position, DamageType.Penetrate);
        if (radiance)
            Util.SpawnSunOrBrain(ObjectName.Sun, character.transform.position, 5);
    }

    /// <summary>
    /// 动画事件：喷雾结束
    /// </summary>
    public void AttackCompleted()
    {
        ParticleManage(false);
        ShootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
        ShootCompleted = true;
        animator.SetBool("Action", false);
        ChangeState(PlantState.Idle);
    }

    protected void ParticleManage(bool open)
    {
        if (particles == null) return;
        foreach (var particle in particles)
        {
            if (particle == null) continue;
            if (open)
            {
                particle.gameObject.SetActive(true);
                particle.Play();
            }
            else
            {
                particle.Stop();
                particle.gameObject.SetActive(false);
            }
        }
    }

    protected void ParticleColorChanger(Color color)
    {
        if (particles == null) return;
        foreach (var particle in particles)
        {
            if (particle == null) continue;
            var mainModule = particle.main;
            mainModule.startColor = color;
        }
    }

    protected void ParticleSpeedChanger(float speed)
    {
        if (particles == null) return;
        foreach (var particle in particles)
        {
            if (particle == null) continue;
            var mainModule = particle.main;
            mainModule.startSpeed = speed;
        }
    }
}
