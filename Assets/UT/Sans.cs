using DG.Tweening;
using System.Collections;
using System.Drawing;
using UnityEngine;

public class Sans : PeaShooter
{
    [SerializeField] private GameObject gasterBlaster;

    [SerializeField] private int spawnCount = 0;
    private Collider2D target;
    [SerializeField] private AudioClip music;

    protected override void Awake()
    {
        base.Awake();
        AudioManager.Instance.bgmPlayer.PlayMusic(music);
    }

    protected override void Update()
    {
        base.Update();
        if (Elite)
        {
            if (spawnCount == 0)
                return;
            if (spawnCount % 20 == 0)
            {
                StartCoroutine(Windmill());
                spawnCount++;
            }
            else if (spawnCount % 5 == 0)
            {
                if (target == null)
                    return;

                target.transform.DOMoveX(10, 1f);
            }
        }
    }

    protected IEnumerator Windmill()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector2 spawnPoint = GetCircularMotionPoint();
            Vector2 dir1 = (new Vector2(0, 0) - spawnPoint).normalized;
            float angle = Mathf.Atan2(dir1.y, dir1.x) * Mathf.Rad2Deg;
            GBInitial(spawnPoint, angle);
            yield return new WaitForSeconds(0.1f);
        }
    }

    public Vector2 GetCircularMotionPoint(float radius = 3f, float speed = 360f)
    {
        // speed: 角速度（弧度/秒），1表示每秒转1弧度
        float angle = Time.time * speed;

        float x = radius * Mathf.Cos(angle);
        float y = radius * Mathf.Sin(angle);

        return new Vector2(x, y);
    }

    void GBInitial(Vector2 spawnPoint, float angle)
    {
        GameObject gasterBlaster = ObjectPool.Instance.GetFromPool(this.gasterBlaster.name);
        gasterBlaster.transform.rotation = Quaternion.Euler(0, 0, angle + 90);
        gasterBlaster.GetComponent<GasterBlaster>().shooter = gameObject;
        gasterBlaster.GetComponent<GasterBlaster>().ShootPoint = spawnPoint;
    }

    protected override void Initial()
    {
        shootSpeed = 1.0f;
        detectedRange = baseDetectedRange;
    }


    protected override void UpdateIdle()
    {
        target = Physics2D.OverlapCircle(transform.position, 8f, enemyLayer);
        if (target != null)
        {
            if (shootDuration > 0)
                return;

            shootCompleted = false;
            ChangeState(PlantState.Action);
        }
    }

    public override void Attack()
    {
        for (int i = 0; i < shootCount; i++)
        {
            float randomX = Random.Range(transform.position.x - 1f, transform.position.x + 1f);
            float randomY = Random.Range(transform.position.y - 1f, transform.position.y + 1f);
            Vector2 spawnPoint = new(randomX, randomY);
            Vector2 targetPosition = target.transform.position;
            targetPosition.x -= 0.5f;
            Vector3 direction = (targetPosition - spawnPoint).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            GBInitial(spawnPoint, angle);
        }
        // 刷新冷却时间
        shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
        spawnCount++;
    }



    protected override void SpecialEffect()
    {
        if (Elite)
        {
            shootCount = 3;
            return;
        }
        if (upgradeCount == 0)
        {
            shootCount = 1;
        }
        else if (upgradeCount == 1)
        {
            shootCount = 2;
        }
    }

}
