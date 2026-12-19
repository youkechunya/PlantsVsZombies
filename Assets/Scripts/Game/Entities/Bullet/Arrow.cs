using System.Collections;
using UnityEngine;

public class Arrow : BaseBullet
{
    [Header("箭矢设置")]
    public float initialAngle;

    protected float arcHeight = 0.3f;

    protected bool rotateFollowArc = true;

    protected Vector3 arrowTargetPosition;

    private Coroutine arcCoroutine;

    /// <summary>本次飞行是否已经命中，避免重复结算</summary>
    private bool hasHit;

    protected override void OnEnable()
    {
        base.OnEnable();
        arcCoroutine = null;
        hasHit = false;
    }

    public void SetInitialAngle(float angle)
    {
        initialAngle = angle;
    }

    /// <summary>
    /// 重写初始化，走箭矢自己的抛物线逻辑
    /// </summary>
    public override void InitializedProjectile(
        int row, GameObject shooter,
        bool throwable = false, bool antiAir = false, bool antiAirAndGround = false,
        DamageType damageType = DamageType.Physics,
        bool needRotate = false, float rotation = 0, bool spike = false,
        Vector3 startPosition = new(), GameObject targetObj = null,
        Vector3 targetPosition = new(), bool track = false,
        bool needChangeRow = false, float changeRowY = 0, float changeRowPosition = 0)
    {
        // 先调用基类完成通用初始化
        base.InitializedProjectile(
            row, shooter, throwable, antiAir, antiAirAndGround, damageType,
            needRotate, rotation, spike, startPosition, targetObj,
            targetPosition, track, needChangeRow, changeRowY, changeRowPosition);

        arrowTargetPosition = targetPosition;
        hasHit = false;

        if (parabolicMotionCoroutine != null)
        {
            StopCoroutine(parabolicMotionCoroutine);
            parabolicMotionCoroutine = null;
        }

        if (rb != null)
            rb.velocity = Vector2.zero;

        // 应用初始角度
        transform.parent.rotation = Quaternion.Euler(0, 0, initialAngle);

        // 启动箭矢抛物线
        if (arcCoroutine != null)
            StopCoroutine(arcCoroutine);
        arcCoroutine = StartCoroutine(ArrowArcMotion(startPosition, arrowTargetPosition));
    }

    /// <summary>
    /// 小抛物线运动：二次贝塞尔，顶点高度由 arcHeight 控制
    /// 每帧移动后立即做碰撞检测，命中即结算
    /// </summary>
    protected virtual IEnumerator ArrowArcMotion(Vector3 start, Vector3 end)
    {
        // 控制点：中点抬高 arcHeight
        Vector3 peakPoint = new(
            (start.x + end.x) * 0.5f,
            Mathf.Max(start.y, end.y) + arcHeight,
            0f
        );

        // 估算弧长决定时长，保证视觉速度均匀
        float arcLength = 0f;
        Vector3 prev = start;
        const int sampleCount = 60;
        for (int i = 1; i <= sampleCount; i++)
        {
            float t = i / (float)sampleCount;
            Vector3 p = QuadraticBezier(start, peakPoint, end, t);
            arcLength += Vector3.Distance(prev, p);
            prev = p;
        }

        float duration = Mathf.Max(arcLength / Mathf.Max(moveSpeed, 0.01f), 0.05f);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            Vector3 pos = QuadraticBezier(start, peakPoint, end, t);
            transform.parent.position = pos;

            // 跟随抛物线切线旋转
            if (rotateFollowArc)
            {
                Vector3 tangent = QuadraticBezierTangent(start, peakPoint, end, t);
                if (tangent.sqrMagnitude > 0.0001f)
                {
                    float angle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;
                    transform.parent.rotation = Quaternion.Euler(0, 0, angle);
                }
            }

            if (CheckHitAndResolve())
                yield break;

            yield return null;
        }

        // 到达终点，做最后一次检测
        transform.parent.position = end;

        if (CheckHitAndResolve())
            yield break;

        // 没有命中任何目标：播放特效并回收
        HitSpecialEffect(null);
        ReturnSelf();
    }

    /// <summary>
    /// 检测当前帧是否命中敌人/雪橇/地面，命中则结算并返回 true
    /// </summary>
    protected virtual bool CheckHitAndResolve()
    {
        if (hasHit)
            return true;

        BaseCharacter target = CheckEnemyBeHitInRange();
        if (target != null)
        {
            TryHit(target);
            hasHit = true;
            ReturnSelf();
            return true;
        }

        GroundRow groundRow = CheckGroundBeHitInRange();
        if (groundRow != null)
        {
            HitSpecialEffect(null);
            hasHit = true;
            ReturnSelf();
            return true;
        }

        return false;
    }

    /// <summary>
    /// 统一回收入口
    /// </summary>
    private void ReturnSelf()
    {
        if (arcCoroutine != null)
        {
            StopCoroutine(arcCoroutine);
            arcCoroutine = null;
        }
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }

    /// <summary>二次贝塞尔曲线取点</summary>
    protected static Vector3 QuadraticBezier(Vector3 p0, Vector3 p1, Vector3 p2, float t)
    {
        float u = 1f - t;
        return u * u * p0 + 2f * u * t * p1 + t * t * p2;
    }

    /// <summary>二次贝塞尔曲线切线（未归一化）</summary>
    protected static Vector3 QuadraticBezierTangent(Vector3 p0, Vector3 p1, Vector3 p2, float t)
    {
        // B'(t) = 2(1-t)(p1-p0) + 2t(p2-p1)
        return 2f * (1f - t) * (p1 - p0) + 2f * t * (p2 - p1);
    }

    public override void ReturnToPool()
    {
        if (arcCoroutine != null)
        {
            StopCoroutine(arcCoroutine);
            arcCoroutine = null;
        }
        hasHit = false;
        base.ReturnToPool();
    }
}
