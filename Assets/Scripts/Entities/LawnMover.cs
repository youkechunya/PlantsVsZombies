using UnityEngine;

public class LawnMover : MonoBehaviour
{
    protected Rigidbody2D rb;
    protected bool moving;
    protected readonly float moveSpeed = 150f;

    /// <summary>
    ///  所属行
    /// </summary>
    public int belongRow;

    [SerializeField] private LayerMask enemyLayer;

    protected void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    protected virtual void Update()
    {
        if (!moving)
            return;

        if (transform.position.x > 10)
            GameEvents.OnReturnToPool(gameObject.name, gameObject);

        RaycastHit2D[] zombies = Physics2D.BoxCastAll(transform.position, new Vector2(0.1f, 9f), 0, -transform.right, 0.1f, enemyLayer);
        if (zombies.Length == 0)
            return;

        foreach (var zombie in zombies)
        {
            if (!zombie.transform.TryGetComponent(out BaseZombie zombieConfig))
                return;

            if (zombieConfig.row == belongRow)
                zombieConfig.InstantDead();
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        // 如果没检测到僵尸组件就跳出
        if (!collision.TryGetComponent(out BaseZombie zombie))
            return;

        // 忽视魅惑僵尸
        if (zombie.Bewitched)
            return;

        if (zombie.row != belongRow)
            return;

        if (zombie.rotate)
            return;

        if (!moving)
        {
            AudioManager.Instance.sfxPool.PlaySFX("lawnmower");
            moving = true;
            rb.velocity = moveSpeed * Time.deltaTime * Vector2.right;
        }
    }
}
