using UnityEngine;

public class LawnMover : MonoBehaviour
{
    protected Rigidbody2D rb;
    protected Animator animator;
    protected bool moving;
    protected readonly float moveSpeed = 3f;

    /// <summary>
    ///  所属行
    /// </summary>
    [SerializeField] private int belongRow;
    public int BelongRow
    {
        get { return belongRow; }
        set
        {
            belongRow = value;
            int mapIndex = Util.GetRowInMapIndex(BelongRow, LevelManager.Instance.levelConfig.gridConfig);
            onRoof = LevelManager.Instance.levelConfig.mapConfig.maps[mapIndex].onRoof;
            if (onRoof)
            {
                float y = Util.CalculateRoofYOffset(transform.position.x, BelongRow, 0.1f);
                transform.position = new(transform.position.x, y);
            }
            deadEdge = LevelManager.Instance.levelConfig.gridConfig.grids[mapIndex].bottomRightCorner.y;
        }
    }

    [SerializeField] private LayerMask enemyLayer;

    private readonly RaycastHit2D[] hitBuffer = new RaycastHit2D[99];
    private Vector2 detectedSize = new(0.2f, 5f);
    protected float deadEdge;

    protected bool onRoof;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    protected virtual void Update()
    {
        if (!moving)
            return;

        if (onRoof)
        {
            float y = Util.CalculateRoofYOffset(transform.position.x, BelongRow, 0.1f);
            transform.position = new(transform.position.x, y);
        }

        if (transform.position.x > deadEdge)
            Destroy(gameObject);

        int hitCount = Physics2D.BoxCastNonAlloc(transform.position, detectedSize, 0, Vector2.right, hitBuffer, 0.1f, enemyLayer);

        for (int i = 0; i < hitCount; i++)
        {
            if (hitBuffer[i].transform.TryGetComponent(out BaseZombie zombie) && zombie.Row == BelongRow)
            {
                zombie.InstantDead(gameObject);
            }
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        // 如果没检测到僵尸组件就跳出
        if (!collision.TryGetComponent(out BaseZombie zombie))
            return;

        // 忽视魅惑僵尸
        if (zombie.bewitched)
            return;

        if (zombie.Row != BelongRow)
            return;

        if (zombie.rotate)
            return;

        if (zombie.bungi)
            return;

        if (!moving)
        {
            Active();
        }
    }

    public void Active()
    {
        if (ZombieSpawner.Instance != null)
            ZombieSpawner.Instance.OnMowerUsed(BelongRow);
        AudioManager.Instance.sfxPool.PlaySFX("lawnmower");
        moving = true;
        animator.SetTrigger("Moving");
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
        rb.velocity = moveSpeed * Vector2.right;
    }
}
