using System.Collections.Generic;
using UnityEngine;

public class Stinky : BaseUnit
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
    [SerializeField] private float returnXPosition = -3.6f;
    private readonly float waitTimeAtBase = 1.5f;
    private float waitingTimer;

    // 状态
    private bool moving;
    private bool turning;
    private bool mining;
    [SerializeField] private Direction direction = Direction.Left;

    private readonly List<Ore> oreList = new();

    public int MaxOreCapacity => maxOreCapacity;

    private readonly int cols;

    // 动画哈希
    private readonly int MovingHash = Animator.StringToHash("Moving");
    private readonly int MiningHash = Animator.StringToHash("Mining");
    private readonly int TurningHash = Animator.StringToHash("Turning");

    [SerializeField] private Ore currentOre;

    [SerializeField] private StinkyState state;

    public void OuterInitialized(int row,Vector3 position)
    {
        Row = row;
        transform.position = position;
        returnXPosition = position.x;
        UpdateSortingLayer();
    }

    protected override void Initialized()
    {
        base.Initialized();
        turning = false;
        moving = false;
        mining = false;
        miningCooldown = miningInterval;
        waitingTimer = waitTimeAtBase;
        //cols = LevelManager.Instance.levelConfig.gridConfig.Cols;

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
        //if (turning)
        //    return;

        //if (currentOre == null)
        //{
        //    Ore detect = DetectedOre();
        //    if (detect == null)
        //    {
        //        moving = false;
        //        UpdateAnimator();
        //        return;
        //    }
        //    currentOre = detect;
        //}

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
        // 判断基地在左边还是右边
        bool baseIsLeft = returnXPosition < transform.position.x;

        // 如果方向不对，先转向
        if ((baseIsLeft && direction != Direction.Left) || (!baseIsLeft && direction != Direction.Right))
        {
            turning = true;
            moving = false;
            UpdateAnimator();
            return;
        }

        // 检查是否到达基地（误差范围 0.1）
        float distanceToBase = Mathf.Abs(transform.position.x - returnXPosition);
        if (distanceToBase <= 0.1f)
        {
            // 到达基地，停止移动
            moving = false;
            UpdateAnimator();

            if (waitingTimer > 0)
            {
                waitingTimer -= Time.deltaTime;
                return;
            }

            // 结算矿石
            int oreValue = CalculateOreValue();
            CashManager.Instance.AddCash(oreValue);
            oreList.Clear();
            waitingTimer = waitTimeAtBase;
            currentOre = null;
            state = StinkyState.Moving;
            return;
        }

        // 向基地移动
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

    //private Ore DetectedOre()
    //{
        //Ore nearestOre = null;
        //float nearestDistance = float.MaxValue;

        //for (int i = 0; i < cols; i++)
        //{
        //    Vector3Int position = new(i, Row);
        //    Ore ore = GridManager.Instance.GetOre(position);
        //    if (ore != null && ore.gameObject.activeInHierarchy)
        //    {
        //        float distance = Vector3.Distance(transform.position, ore.transform.position);
        //        if (distance < nearestDistance)
        //        {
        //            nearestDistance = distance;
        //            nearestOre = ore;
        //        }
        //    }
        //}
        //return nearestOre;
    //}

    public override void UpdateSortingLayer()
    {
        sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder + 4;
    }
}