using UnityEngine;

public class FumeShroom : PeaShooter
{
    protected BaseShroom shroom;

    [SerializeField] protected ParticleSystem[] particles;
    [SerializeField] protected Color normalColor;
    [SerializeField] protected Color snowColor;

    [SerializeField] protected int baseDamage = 20;
    protected int damage;

    protected override void Update()
    {
        if (shroom.IsSleeping)
            return;

        base.Update();
    }

    protected override void OnDisable()
    {
        ParticleManage(false);
        base.OnDisable();
    }

    protected void ParticleManage(bool open)
    {
        foreach (var particle in particles)
        {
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
        foreach (var particle in particles)
        {
            var mainModule = particle.main;
            mainModule.startColor = color;
        }
    }

    protected void ParticleSpeedChanger(float speed)
    {
        foreach (var particle in particles)
        {
            var mainModule = particle.main;
            mainModule.startSpeed = speed;
        }
    }

    protected override void Initial()
    {
        shroom = GetComponent<BaseShroom>();
        if (shroom == null)
        {
            Debug.LogError("铸币又忘了加脚本啦！");
            return;
        }
        detectedRange = baseDetectedRange;
        damage = baseDamage;
        ParticleColorChanger(normalColor);
        ParticleManage(false);
    }

    public override void Attack()
    {
        ParticleManage(true);

        RaycastHit2D[] hits = Physics2D.BoxCastAll(transform.position, new Vector2(1f, 4f), 0f, transform.right, detectedRange, enemyLayer);

        bool frozen = false;
        float random = Random.Range(0.0f, 100.0f);
        if (random <= 4.0f)
            frozen = true;
        foreach (var hit in hits)
        {
            BaseZombie zombie = hit.collider.GetComponent<BaseZombie>();
            if (zombie.flyable)
                continue;
            if (zombie.row != row)
                continue;

            if (Elite)
            {
                if (frozen)
                    zombie.OnDebuffGetter += zombie.TryFrozen;
                else
                    zombie.OnDebuffGetter += zombie.TrySlowed;

                zombie.OnDebuffGetter?.Invoke(true);
                zombie.OnDebuffGetter = null;
            }
            zombie.TakeDamage(gameObject, damage, transform.position, false, true);
            if (Radiance)
                Util.SpawnSun(ObjectManager.Instance.sun, zombie.transform.position, 5);
        }

        // 播放声音
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
    }

    public void AttackCompleted()
    {
        ParticleManage(false);
        // 刷新冷却时间
        shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
        shootCompleted = true;
        animator.SetBool("Action", false);
        ChangeState(PlantState.Idle);
    }

    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            detectedRange = 8f;
            ParticleSpeedChanger(detectedRange * 2);
            ParticleColorChanger(snowColor);
            return;
        }
        if (upgradeCount == 0)
        {
            detectedRange = baseDetectedRange;
            ParticleColorChanger(normalColor);
        }
        else if (upgradeCount == 1)
        {
            detectedRange = 8f;
        }
        ParticleSpeedChanger(detectedRange * 2);
    }

    protected override void FirepowerUpgrade()
    {
        damage = (int)(damage * 1.5f);
    }
}
