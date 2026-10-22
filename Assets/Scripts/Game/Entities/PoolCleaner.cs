using DG.Tweening;
using UnityEngine;

public class PoolCleaner : LawnMover
{
    Collider2D coll;

    [HideInInspector] public Vector3 detectOffset;
    [SerializeField] protected LayerMask poolLayer;
    protected bool inPool;

    private void Awake()
    {
        coll = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
    }

    protected override void Update()
    {
        base.Update();
        RaycastHit2D hit = Physics2D.Raycast(transform.position + detectOffset, transform.right, 0.1f, poolLayer);
        if (hit.collider != null)
        {
            if (!inPool)
            {
                inPool = true;
                detectOffset.y = 0.2f;
                transform.DOMoveY(transform.position.y - 0.15f, 0.25f).OnComplete(() =>
                {
                    GameObject splash = ObjectPool.Instance.GetFromPool("Splash");
                    splash.transform.position = transform.position + new Vector3(-0.4f, 0.1f);
                }).SetLink(gameObject);
                coll.offset = new Vector2(-0.42f, 0.88f);
                AudioManager.Instance.sfxPool.PlaySFX("zombiesplash");
            }
            animator.SetBool("Swimming", true);
        }
        else
        {
            if (inPool)
            {
                inPool = false;
                detectOffset.y = 0f;
                transform.DOMoveY(transform.position.y + 0.15f, 0.25f).SetLink(gameObject);
                coll.offset = new Vector2(-0.42f, 0.24f);
            }
            animator.SetBool("Swimming", false);
        }
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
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

        base.OnTriggerEnter2D(collision);
        animator.SetTrigger("Moving");
        animator.SetBool("Eating", true);
    }

    public void EatingCompleted() => animator.SetBool("Eating", false);
}
