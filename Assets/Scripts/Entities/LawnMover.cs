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

    protected void Start()
    {
        rb = GetComponent<Rigidbody2D>();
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

        zombie.TakeDamage(gameObject, 9999999, transform.position);
        if (!moving)
        {
            AudioManager.Instance.sfxPool.PlaySFX("lawnmower");
            moving = true;
            rb.velocity = moveSpeed * Time.deltaTime * Vector2.right;
        }
    }
}
