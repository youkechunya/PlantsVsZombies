using UnityEngine;

public class BossBall : MonoBehaviour
{
    [SerializeField] protected Transform groundDetectedPosition;
    protected int row;
    [Header("是否为火球？（否则为冰球）")]
    public bool isFireBall;

    protected bool initialized;

    [SerializeField] protected GameObject disappearParticle;
    protected Vector3[] offset = new Vector3[4] { new(0.2f, 0.2f), new(0.2f, -0.2f), new(-0.2f, -0.2f), new(-0.2f, 0.2f) };

    [SerializeField] protected Transform tailingSpawner;
    [SerializeField] protected GameObject tailingObject;
    [SerializeField] protected Sprite[] tailingSprites;
    protected float tailingDuration = 0.1f;
    protected float tailingTimer = 0;

    protected void Update()
    {
        if (!initialized)
            return;

        if (groundDetectedPosition != null)
        {
            GroundUpdater();
        }

        if (tailingTimer > 0)
        {
            tailingTimer -= Time.deltaTime;
            return;
        }
        tailingTimer = tailingDuration;
        GameObject tailing = ObjectPool.Instance.GetFromPool(tailingObject.name);
        float xOffset = Random.Range(-0.15f, 0.1f);
        float yOffset = Random.Range(-0.1f, 0.2f);
        tailing.transform.position = tailingSpawner.position + new Vector3(xOffset, yOffset);
        int randomSprite = Random.Range(0, tailingSprites.Length);
        tailing.GetComponent<SpriteRenderer>().sprite = tailingSprites[randomSprite];
    }

    public void Initialized(int row)
    {
        this.row = row;
        initialized = true;
    }

    protected void GroundUpdater()
    {
        float moveSpeed = 5f;

        // 向下检测
        RaycastHit2D checkDown = GetRowGround(-transform.up);
        if (checkDown.collider != null)
        {
            float distanceToGround = checkDown.distance;
            if (distanceToGround > 0.01f)
            {
                float moveDistance = Mathf.Min(moveSpeed * Time.deltaTime, distanceToGround);
                transform.position += Vector3.down * moveDistance;
            }
            return;
        }

        // 向下没检测到，向上检测（在地板下面）
        RaycastHit2D checkUp = GetRowGround(transform.up);
        if (checkUp.collider != null)
        {
            float distanceToGround = checkUp.distance;
            if (distanceToGround > 0.01f)
            {
                float moveDistance = Mathf.Min(moveSpeed * Time.deltaTime, distanceToGround);
                transform.position += Vector3.up * moveDistance;
            }
            return;
        }
    }

    protected RaycastHit2D GetRowGround(Vector3 direction)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(groundDetectedPosition.position, direction, Mathf.Infinity, Util.GROUND_LAYER);
        foreach (RaycastHit2D hit in hits)
        {
            GroundRow groundRow = hit.collider.GetComponent<GroundRow>();
            if (groundRow != null && groundRow.row == row)
                return hit;
        }
        return new RaycastHit2D();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out BasePlant plant))
        {
            if (plant.row != row)
                return;
            plant.TakeDamage(null, plant.Health, Vector3.zero, DamageType.True);
        }
        if (collision.TryGetComponent(out LawnMover mover))
            if (mover.belongRow ==  row)
                Destroy(collision.gameObject);
    }

    public void Eliminate()
    {
        for (int i = 0; i < 4; i++)
        {
            GameObject particle = ParticlePool.Instance.GetFromPool(disappearParticle.name);
            particle.transform.position = transform.position + offset[i];
        }
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
