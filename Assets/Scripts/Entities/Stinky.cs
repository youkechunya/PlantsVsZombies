using System.Collections.Generic;
using UnityEngine;

public class Stinky : BaseCharacter
{
    private enum StinkyState
    {
        /// <summary>
        /// 移动
        /// </summary>
        Moving,
        /// <summary>
        /// 采矿中
        /// </summary>
        Mining,
        /// <summary>
        /// 返回基地倒矿
        /// </summary>
        Returning
    }

    private enum Direction { Left, Right }

    private readonly float miningInterval = 3f;
    private float miningCooldown;
    private readonly int maxOreCapacity = 5;
    private readonly float returnXPosition = -3.6f;
    private readonly float waitTimeAtBase = 1.5f;
    private float waitingTimer;

    // 状态
    private bool moving;
    private bool turning;
    private bool mining;
    [SerializeField] private Direction direction = Direction.Left;

    private readonly List<Ore> oreList = new();

    public int MaxOreCapacity => maxOreCapacity;

    private int cols;

    // 动画哈希
    private static readonly int MovingHash = Animator.StringToHash("Moving");
    private static readonly int MiningHash = Animator.StringToHash("Mining");
    private static readonly int TurningHash = Animator.StringToHash("Turning");

    [SerializeField] private Ore currentOre;

    [SerializeField] private StinkyState state;

    protected override void Initialized()
    {
        base.Initialized();
        turning = false;
        moving = false;
        mining = false;
        miningCooldown = miningInterval;
        waitingTimer = waitTimeAtBase;
        cols = LevelManager.Instance.levelConfig.gridConfig.Cols;

        direction = Direction.Left;
        transform.localScale = new Vector3(1, 1, 1);
        UpdateAnimator();
    }

    protected override void Update()
    {
        base.Update();

        switch (state)
        {
            case StinkyState.Moving:
                UpdateMoving();
                break;
            case StinkyState.Mining:
                UpdateMining();
                break;
            case StinkyState.Returning:
                UpdateReturning();
                break;
        }
    }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        if (IsDead)
            return;

        if (IsInvincible)
            return;

        if (ForceProtecting)
            return;

        if (IgnoreNextDamage)
        {
            IgnoreNextDamage = false;
            return;
        }

        base.TakeDamage(attacker, damage, hitPoint, damageType);

        Health -= DamageCalculate(damage);
        OnHealthBarUpdate?.Invoke();
        if (Health <= 0)
        {
            IsDead = true;
            Dead(attacker);
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
            return;
        }
        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.OreMinerUnderAttack);
    }

    private void UpdateMining()
    {
        if (currentOre == null)
        {
            state = StinkyState.Moving;
            mining = false;
            UpdateAnimator();
            return;
        }

        if (miningCooldown > 0)
        {
            miningCooldown -= Time.deltaTime;
            return;
        }

        if (oreList.Count == MaxOreCapacity)
        {
            state = StinkyState.Returning;
            mining = false;
            moving = false;
            UpdateAnimator();
            return;
        }

        bool result = currentOre.Mine();
        if (result)
        {
            oreList.Add(currentOre);
            miningCooldown = miningInterval;
        }
        else
        {
            currentOre = null;
            state = StinkyState.Moving;
            mining = false;
            moving = false;
            UpdateAnimator();
        }
    }

    private void UpdateMoving()
    {
        if (turning)
            return;

        if (currentOre == null)
        {
            Ore detect = DetectedOre();
            if (detect == null)
            {
                moving = false;
                UpdateAnimator();
                return;
            }
            currentOre = detect;
        }

        // 检查是否到达矿石位置
        if (Mathf.Abs(transform.position.x - currentOre.transform.position.x) < 0.1f)
        {
            moving = false;
            mining = true;
            state = StinkyState.Mining;
            miningCooldown = miningInterval;
            UpdateAnimator();
            return;
        }

        // 检查是否需要转向
        bool oreIsLeft = currentOre.transform.position.x < transform.position.x;

        if (direction == Direction.Left && !oreIsLeft)
        {
            turning = true;
            moving = false;
            UpdateAnimator();
            return;
        }
        else if (direction == Direction.Right && oreIsLeft)
        {
            turning = true;
            moving = false;
            UpdateAnimator();
            return;
        }

        moving = true;
        mining = false;
        UpdateAnimator();
    }

    private void UpdateReturning()
    {
        if (direction != Direction.Left)
        {
            turning = true;
            moving = false;
            UpdateAnimator();
            return;
        }

        if (transform.position.x <= returnXPosition)
        {
            moving = false;
            UpdateAnimator();

            if (waitingTimer > 0)
            {
                waitingTimer -= Time.deltaTime;
                return;
            }

            int oreValue = CalculateOreValue();
            CashManager.Instance.AddCash(oreValue);
            oreList.Clear();
            waitingTimer = waitTimeAtBase;
            currentOre = null;
            state = StinkyState.Moving;
            return;
        }

        moving = true;
        mining = false;
        UpdateAnimator();
    }

    private int CalculateOreValue()
    {
        int result = 0;
        foreach(var ore in oreList)
        {
            if (ore.oreType == OreType.Tib)
                result += 100;
            else if (ore.oreType == OreType.Gem)
                result += 200;
        }
        return result;
    }

    /// <summary>
    /// 动画事件 - 转向完成
    /// </summary>
    private void Turning()
    {
        if (direction == Direction.Left)
        {
            direction = Direction.Right;
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            direction = Direction.Left;
            transform.localScale = new Vector3(1, 1, 1);
        }

        turning = false;
        UpdateAnimator();
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;

        animator.SetBool(MovingHash, moving);
        animator.SetBool(MiningHash, mining);
        animator.SetBool(TurningHash, turning);
    }

    private Ore DetectedOre()
    {
        for (int i = 0; i < cols; i++)
        {
            Vector3Int position = new(i, LevelManager.Instance.totalRow - row - 1);
            Ore ore = GridManager.Instance.GetOre(position);
            if (ore != null && ore.gameObject.activeInHierarchy)
                return ore;
        }
        return null;
    }

    public override void UpdateSortingLayer()
    {
        sortingGroup.sortingOrder = row * eachRowSortingOrder + 4;
    }
}