using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class LawnMover : MonoBehaviour
{
    protected Rigidbody2D rb;
    protected Animator animator;
    protected bool moving;
    protected readonly float moveSpeed = 3f;

    /// <summary>
    ///  所属行
    /// </summary>
    public int belongRow;

    [SerializeField] private LayerMask enemyLayer;

    private readonly RaycastHit2D[] hitBuffer = new RaycastHit2D[99];
    private Vector2 detectedSize = new(0.2f, 5f);

    protected void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        if (LevelManager.Instance.levelConfig.mapType == MapType.RoofDay || LevelManager.Instance.levelConfig.mapType == MapType.RoofNight)
        {
            float y = Util.CalculateRoofYOffset(transform.position.x, belongRow, 0.1f);
            transform.position = new(transform.position.x, y);
        }
    }

    protected virtual void Update()
    {
        if (!moving)
            return;

        if (LevelManager.Instance.levelConfig.mapType == MapType.RoofDay || LevelManager.Instance.levelConfig.mapType == MapType.RoofNight)
        {
            float y = Util.CalculateRoofYOffset(transform.position.x, belongRow, 0.1f);
            transform.position = new(transform.position.x, y);
        }

        if (transform.position.x > 10)
            GameEvents.OnReturnToPool(gameObject.name, gameObject);

        int hitCount = Physics2D.BoxCastNonAlloc(transform.position, detectedSize, 0, Vector2.right, hitBuffer, 0.1f, enemyLayer);

        for (int i = 0; i < hitCount; i++)
        {
            if (hitBuffer[i].transform.TryGetComponent(out BaseZombie zombie) && zombie.row == belongRow)
            {
                zombie.InstantDead();
            }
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

        if (zombie is BungiZombie)
            return;

        if (!moving)
        {
            AudioManager.Instance.sfxPool.PlaySFX("lawnmower");
            moving = true;
            animator.SetTrigger("Moving");
            rb.velocity = moveSpeed * Vector2.right;
        }
    }
}
