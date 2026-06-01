using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class BaseProjectile : MonoBehaviour, IReturnable
{
    public Action<BaseProjectile> OnReturnToPool;

    protected Rigidbody2D rb;

    protected readonly float moveSpeed = 5f;
    [SerializeField] protected int baseDamage = 20;
    protected int damage;

    /// <summary>
    /// 上一帧的位置
    /// </summary>
    protected Vector2 lastPosition;
    /// <summary>
    /// 敌人层级
    /// </summary>
    public LayerMask enemyLayer;

    [SerializeField] protected AudioClip[] soundClips;

    [SerializeField] protected GameObject hitParticle;
    public float hitParticleScale = 1f;

    public bool throwable;
    public Vector3 startPosition;
    public Vector3 targetPosition;

    public bool penetrate;

    [SerializeField] protected GameObject shooter;
    public GameObject Shooter
    {
        get => shooter;
        set
        {
            shooter = value;
            if (value == null) return;

            lastPosition = Shooter.transform.position;
            enemyLayer = shooter.GetComponent<BaseCharacter>().enemyLayer;
            DamageCalculator();

            if (throwable)
            {
                float distance = targetPosition.x - shooter.transform.position.x;
                // 解释：地图总长度为 8 ，后续如果扩大地图要改为变量赋值，距离 / 总长度获取到修正比，0.45 是自己写的距离限制，-0.6 为贴脸修正
                float fixedOffset = distance / 7f * 0.4f - 0.4f;
                StartCoroutine(ParabolicMotion(startPosition, targetPosition + new Vector3(fixedOffset, 0), 2.5f));
            }
            else
            {
                rb.velocity = moveSpeed * transform.parent.right;
            }
            if (hitParticle != null)
                hitParticle.SetActive(true);
        }
    }

    [SerializeField] protected int row;
    public int Row
    {
        get { return row; }
        set
        {
            row = value;
        }
    }
    /// <summary>
    /// 开始时的位移（用于三线等）
    /// </summary>
    public Tween startMovingTween;

    protected float detectedRange = 0.02f;
    protected Vector3 detectedBoxSize;
    public bool needChangeRow;
    public float changeRowY;

    public bool antiAir;

    public bool unchangeable;

    /// <summary>
    /// 光辉效果
    /// </summary>
    public bool radiance;

    protected virtual void Awake()
    {
        rb = GetComponentInParent<Rigidbody2D>();
        detectedBoxSize = new(detectedRange, 1f);
    }

    private void OnEnable()
    {
        needChangeRow = false;
    }

    protected virtual void Update()
    {
        if (transform.position.x > 6f || transform.position.x < -6f || transform.position.y > 8.5f || transform.position.y < -4f)
            GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);

        RaycastHit2D hit = DetectedEnemy(detectedRange, enemyLayer);
        if (hit.collider == null)
            return;

        if (hit.collider.TryGetComponent(out BaseCharacter enemy))
        {
            if (!enemy.projectileAttackable)
                return;

            Hit(enemy);
        }
        else if (hit.collider.TryGetComponent(out Bobsled bobsled))
        {
            if (row == bobsled.row)
            {
                HitEvent(bobsled);
            }
            else if (row >= 10)
            {
                Hit(enemy);
            }
        }
    }

    protected virtual void OnDisable()
    {
        OnReturnToPool?.Invoke(this);
        startMovingTween.Kill();
        // 回收时清零速度，避免下次启用时残留
        if (rb != null)
            rb.velocity = Vector2.zero;
        shooter = null;
    }

    protected RaycastHit2D DetectedEnemy(float detectRange, LayerMask enemyLayer)
    {
        RaycastHit2D[] hits = Physics2D.BoxCastAll(transform.position, detectedBoxSize, 0, -transform.right, detectRange, enemyLayer);
        foreach (var hit in hits)
        {
            if (hit.collider == null)
                continue;

            if (hit.collider != null)
            {
                if (hit.collider.GetComponent<Bobsled>() != null)
                    return hit;
                if (!hit.collider.TryGetComponent(out BaseCharacter character))
                    return new RaycastHit2D();

                if (character.row != row && row < 10)
                    return new RaycastHit2D();
                if (hit.collider.CompareTag("AbsoluteImmunity"))
                    return new RaycastHit2D();
                return hit;
            }
        }
        return new RaycastHit2D();
    }

    protected virtual void DamageCalculator()
    {
        if (shooter.GetComponent<BaseCharacter>().GetFirepower)
            damage = (int)(baseDamage * 1.5f * shooter.GetComponent<BaseCharacter>().damageMagnification);
        else
            damage = (int)(baseDamage * shooter.GetComponent<BaseCharacter>().damageMagnification);
    }

    protected void Hit(BaseCharacter beHitObject)
    {
        if (beHitObject == null)
            return;

        // 如果不能对空但判定者在空中就跳过
        if (!antiAir && beHitObject.flyable)
            return;

        // 如果对空但判定者在地上也要跳过
        if (antiAir && !beHitObject.flyable)
            return;

        // 潜水的也打不到
        if (beHitObject.diving)
            return;

        if (beHitObject.row == row || row >= 10)
        {
            HitEvent(beHitObject);
        }
    }

    protected virtual void HitEvent(BaseCharacter beHitObject)
    {
        beHitObject.TakeDamage(shooter, damage, transform.position,penetrate:penetrate);
        HitSpecialEffect();
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }

    protected virtual void HitEvent(Bobsled bobsled)
    {
        bobsled.TakeDamage(damage);
        HitSpecialEffect();
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }

    /// <summary>
    /// 攻击特效
    /// </summary>
    protected virtual void HitSpecialEffect()
    {
        if (radiance)
        {
            Util.SpawnSun(ObjectManager.Instance.sun, transform.position, 5);
        }
        if (hitParticle != null)
        {
            GameObject hitParticle = ParticlePool.Instance.GetFromPool(this.hitParticle.name);
            if (hitParticle != null)
                hitParticle.transform.position = transform.position;
            else
            {
                hitParticle = ObjectPool.Instance.GetFromPool(this.hitParticle.name);
                hitParticle.transform.position = transform.position;
            }
            hitParticle.transform.localScale = Vector3.one * hitParticleScale;
        }
        int randomSound = UnityEngine.Random.Range(0, soundClips.Length);
        AudioManager.Instance.sfxPool.PlaySFX(soundClips[randomSound].name);
    }

    protected IEnumerator ParabolicMotion(Vector3 startPosition, Vector3 endPosition, float height)
    {
        float distance = Vector3.Distance(startPosition, endPosition);

        // 固定的垂直速度（米/秒）
        float verticalSpeed = 5f; // 可调整这个值来控制上升/下降快慢
        float timeToPeak = height / verticalSpeed;
        float totalDuration = timeToPeak * 2;

        // 水平速度 = 距离 / 总时间（保持恒定水平速度）
        float horizontalSpeed = distance / totalDuration;

        float elapsedTime = 0f;

        while (elapsedTime < totalDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / totalDuration;

            // 水平移动
            Vector3 horizontalPos = Vector3.Lerp(startPosition, endPosition, t);

            // 使用正弦波实现平滑抛物线（上升下降速度对称）
            // sin(π * t) 从 0->1->0，乘以height得到高度
            float parabolaY = Mathf.Sin(Mathf.PI * t) * height;

            Vector3 newPos = horizontalPos;
            newPos.y = startPosition.y + parabolaY;

            transform.position = newPos;

            yield return null;
        }

        transform.position = endPosition;
        HitSpecialEffect();
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }

    public void ReturnToPool()
    {
        penetrate = false;
        transform.DOKill();
        StopAllCoroutines();
    }
}
