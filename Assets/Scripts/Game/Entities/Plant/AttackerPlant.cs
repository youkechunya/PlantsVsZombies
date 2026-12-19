using System.Collections.Generic;
using UnityEngine;

public abstract class AttackerPlant : BasePlant, IAttackableCharacter
{
    /// <summary>
    /// 可发射子弹
    /// </summary>
    [SerializeField] protected GameObject[] projectile;
    /// <summary>
    /// 子弹
    /// </summary>
    [SerializeField] protected GameObject currentProjectile;
    /// <summary>
    /// 发射点
    /// </summary>
    [SerializeField] protected Transform shootPoint;
    [Space(10)]
    [Header("调试区")]
    /// <summary>
    /// 下次射击间隔
    /// </summary>
    [SerializeField] private float shootDuration = 1.4f;
    protected float ShootDuration
    {
        get => shootDuration;
        set
        {
            shootDuration = value;
        }
    }
    protected float shootDurationMin = 1.36f;
    protected float shootDurationMax = 1.5f;
    protected float shootSpeed = 1.0f;
    private bool readyToShoot = false;
    protected bool ReadyToShoot
    {
        get => readyToShoot;
        set
        {
            readyToShoot = value;
        }
    }
    private bool shootCompleted = true;
    protected bool ShootCompleted
    {
        get => shootCompleted;
        set
        {
            shootCompleted = value;
        }
    }
    /// <summary>
    /// 一次射击数量
    /// </summary>
    [SerializeField] private int shootCount = 1;
    protected int ShootCount
    {
        get => shootCount;
        set
        {
            shootCount = value;
            if (Util.HasParameter(animator, "ShootCount"))
                animator.SetInteger("ShootCount", shootCount);
        }
    }
    [SerializeField] protected int currentShootCount = 0;

    [SerializeField] protected float baseDetectedRange = 8f;
    [SerializeField] protected float detectedRange;

    [Space(10)]

    protected string[] shootSound = new string[2] { "throw1", "throw2" };

    protected int attackCount = 0;

    protected GameObject target;

    protected readonly int attackHash = Animator.StringToHash("Attack");

    protected TargetDetector detector;

    protected bool onlyAntiAir;
    protected virtual bool AntiAirAndGround => false;
    protected virtual bool DivingDetect => false;

    [field: SerializeField]
    public DamageModifier DamageModifier { get; set; }

    protected List<BaseCharacter> detectedListCache = new();

    protected override void Awake()
    {
        base.Awake();
        detector = GetComponent<TargetDetector>();
        if (detector == null)
            detector = gameObject.AddComponent<TargetDetector>();
    }

    protected override void Update()
    {
        base.Update();

        // 攻击冷却计时器
        if (!ReadyToShoot && ShootCompleted && ShootDuration > 0)
        {
            ShootDuration -= Time.deltaTime;
            return;
        }
        if (ShootDuration <= 0)
            ReadyToShoot = true;
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        detectedRange = baseDetectedRange;
        shootSpeed = 1.0f;
        ProjectileInitialized();
        Refresh();
    }

    /// <summary>
    /// 派生类可以在这里挡掉动画事件里的攻击动作（只播动画、不出子弹）
    /// </summary>
    protected virtual bool CanRunAttackAction() => true;

    protected virtual void ProjectileInitialized() { }

    protected override void UpdateIdle()
    {
        // 如果没有检测到敌人就空放
        if (!Detected(transform.right))
            return;

        // 检测到敌人进入攻击状态
        ChangeState(PlantState.Action);
    }

    protected override void UpdateAction()
    {
        // 如果攻击冷却完成就进行一次攻击
        if (ReadyToShoot)
        {
            ReadyToShoot = false;
            ShootCompleted = false;
            AttackMethod();
            ShootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
            return;
        }

        if (Detected(transform.right))
            return;

        target = null;
        Refresh();
        ChangeState(PlantState.Idle);
    }

    protected virtual void AttackMethod()
    {
        animator.SetTrigger(attackHash);
    }

    /// <summary>
    /// 检测敌人（传参为默认方向，如果有多个方向请重写）
    /// </summary>
    /// <param name="dir"></param>
    /// <returns></returns>
    protected virtual bool Detected(Vector2 dir)
    {
        BaseCharacter closest = detector.FindClosestInBox(new DetectParams(
            transform.position, dir, detectedRange, row, enemyLayer,
            onlyAntiAir, DivingDetect, AntiAirAndGround));

        target = closest != null ? closest.gameObject : null;
        return target != null;
    }

    protected abstract void SpawnProjectile();

    protected void Attack()
    {
        // 被挡掉的时候只收尾，不出子弹也不播射击音
        if (!CanRunAttackAction())
        {
            Refresh();
            return;
        }

        OnAttackTriggered();
        PlayShootSound();
        currentShootCount++;
        attackCount++;
        if (currentShootCount >= ShootCount) Refresh();
    }

    protected virtual void OnAttackTriggered()
    {
        SpawnProjectile();
    }

    protected virtual void Refresh()
    {
        ShootCompleted = true;
        currentShootCount = 0;
    }

    protected override void ProperityUpgrade()
    {
        shootSpeed *= 1.4f;
    }

    protected override void UnitSpeedUpgrade()
    {
        shootSpeed *= 1.2f;
    }

    protected void PlayShootSound()
    {
        if (shootSound == null || shootSound.Length == 0)
            return;
        // 播放声音
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound]);
    }
}
