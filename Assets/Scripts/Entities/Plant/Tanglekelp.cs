using UnityEngine;
using UnityEngine.Rendering;

public class Tanglekelp : BasePlant
{
    [SerializeField] private GameObject tanglekelpGrab;

    private bool isSpawn;
    private Vector2 boxSize = new(0.75f, 0.3f);
    private readonly float rightDistance = 0.5f;
    private readonly float leftDistance = 0.3f;
    private Vector3 offset = new(0, 0, 0);
    public float alivePercent = 0;
    private GameObject target;

    protected override void Initialized()
    {
        isSpawn = false;
        base.Initialized();
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle()
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position + offset, boxSize, 0, transform.right, rightDistance, enemyLayer);

        if (hit.collider == null)
        {
            hit = Physics2D.BoxCast(transform.position + offset, boxSize, 0, -transform.right, leftDistance, enemyLayer);
            if (hit.collider == null)
                return;
        }
        if (!hit.collider.TryGetComponent(out BaseCharacter character))
            return;
        if (character.row != row)
            return;

        target = hit.collider.gameObject;
        if (character.IsDead || !character.inPool || character.isGrab)
            return;

        if (!isSpawn)
        {
            isSpawn = true;
            character.Pause = true;
            character.UpdateBuffStatus();
            character.isGrab = true;
            GameObject kelp = ObjectPool.Instance.GetFromPool(tanglekelpGrab.name);
            Vector3 offset = new(-0.6f, 0.3f);
            switch (target.GetComponent<BaseZombie>())
            {
                case SnorkelZombie:
                    offset = new Vector3(-0.5f, -1f);
                    break;
                case DolphinriderZombie:
                    if (character.GetComponent<DolphinriderZombie>().isJump)
                        offset = new Vector3(-2f, -0.8f);
                    else
                        offset = new Vector3(-0.88f, -0.57f);
                    break;
            }
            kelp.transform.position = hit.transform.position + offset;
            TanglekelpGrab grab = kelp.GetComponent<TanglekelpGrab>();
            grab.spawner = this;
            grab.Target = hit.collider.gameObject;
        }
    }

    public void ReturnToPool()
    {
        StopAllCoroutines();
        GridManager.Instance.UpdateGridAfterRemove(this, cellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            alivePercent = 50f;
            return;
        }
        if (upgradeCount == 0)
        {
            alivePercent = 0f;
        }
        else if (upgradeCount == 1)
        {
            alivePercent = 30f;
        }
    }

    public void ResetState()
    {
        isSpawn = false;
    }

    public void EliteSpawn()
    {
        GameObject zombie = ObjectPool.Instance.GetFromPool(target.name);
        BaseZombie zombieConfig = zombie.GetComponent<BaseZombie>();
        zombieConfig.UpdateSortingLayer();
        zombieConfig.row = row;
        zombieConfig.OriginRank = 3;
        zombieConfig.Bewitched = true;
        Vector3 offset = new(0, 0);
        switch (zombieConfig.zombieType)
        {
            case ZombieType.SnorkelZombie:
                offset = new(0, 0.44f);
                break;
            case ZombieType.DolphinriderZombie:
                offset = new(0, 0.4f);
                break;
        }
        zombie.transform.position = transform.position + new Vector3(0, 0.05f) + offset;
        target = null;
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        // 绘制 BoxCast 检测区域
        Vector3 boxCenter = transform.position + offset;
        Vector3 rightEnd = boxCenter + transform.right * rightDistance;
        Vector3 leftEnd = boxCenter - transform.right * leftDistance;

        // 右侧 BoxCast
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(rightEnd, boxSize);
        Gizmos.DrawLine(boxCenter, rightEnd);

        // 左侧 BoxCast
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(leftEnd, boxSize);
        Gizmos.DrawLine(boxCenter, leftEnd);

        // 绘制起点
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(boxCenter, boxSize);
        Gizmos.DrawSphere(boxCenter, 0.05f);

        // 绘制植物中心点
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(transform.position, 0.08f);
    }
}
