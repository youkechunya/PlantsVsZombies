using UnityEngine;

public class FumeShroom : PeaShooter
{
    private BaseShroom shroom;

    [SerializeField] private ParticleSystem particle;
    [SerializeField] private Color normalColor;
    [SerializeField] private Color snowColor;

    [SerializeField] private int baseDamage = 20;
    private int damage;

    protected override void Update()
    {
        if (shroom.IsSleeping)
            return;

        base.Update();
    }

    protected override void OnDisable()
    {
        particle.Stop();
        particle.gameObject.SetActive(false);
        base.OnDisable();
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
        var mainModule = particle.main;
        mainModule.startColor = normalColor;
        particle.Stop();
        particle.gameObject.SetActive(false);
    }

    public override void Attack()
    {
        particle.gameObject.SetActive(true);
        particle.Play();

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
        particle.Stop();
        particle.gameObject.SetActive(false);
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
        var mainModule = particle.main;
        if (Elite)
        {
            detectedRange = 8f;
            mainModule.startSpeed = detectedRange * 2;
            mainModule.startColor = snowColor;
            return;
        }
        if (upgradeCount == 0)
        {
            detectedRange = baseDetectedRange;
            mainModule.startSpeed = detectedRange * 2;
            mainModule.startColor = normalColor;
        }
        else if (upgradeCount == 1)
        {
            detectedRange = 8f;
            mainModule.startSpeed = detectedRange * 2;
        }
    }

    protected override void FirepowerUpgrade()
    {
        damage = (int)(damage * 1.5f);
    }
}
