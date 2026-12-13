using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class SpikeRock : Caltrop
{
    [SerializeField] private Transform shootPoint;
    [SerializeField] private GameObject[] projectile;

    private readonly float bulletDuration = 1.5f;
    private float currentTime = 1.5f;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        baseDamage = 40;
    }

    public override void Attack()
    {
        RaycastHit2D[] hits = Physics2D.BoxCastAll(transform.position + offset, boxSize, 0, transform.up, upDistance, enemyLayer);
        foreach (var hit in hits)
        {
            if (hit.collider == null)
                continue;

            if (hit.collider.TryGetComponent(out BaseCharacter character))
            {
                if (character == null)
                    continue;
                if (character.Row != row)
                    continue;

                character.TakeDamage(gameObject, (int)attack.GetValue(), transform.position, DamageType.Penetrate);
            }
        }
        if (veterancySystem.Rank >= 2)
        {
            SpawnProjectile(projectile[1].name, shootPoint.position, new Vector3(0, 0, 90));
        }
    }

    protected override void Update()
    {
        if (Pause)
            return;
        base.Update();
        if (!Elite)
            return;
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            return;
        }
        currentTime = bulletDuration;
        for (int i = 0; i < 3; i++)
        {
            float ranY = Random.Range(0.2f, 0.5f);
            Vector2 spawnPoint = transform.position + new Vector3(-0.45f, ranY);
            SpawnProjectile(projectile[0].name, spawnPoint, new Vector3(0, 0, 0));
        }
    }

    private void SpawnProjectile(string name, Vector2 spawnPoint, Vector3 rotation)
    {
        GameObject pea = ObjectPool.Instance.GetFromPool(name);
        pea.transform.DOKill();
        pea.transform.SetPositionAndRotation(transform.position, Quaternion.Euler(rotation));
        pea.transform.DOMove(spawnPoint, 0.5f).SetLink(gameObject);
        BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
        if (projectile != null)
        {
            float targetAngle = 0;
            GameObject targetObj = DetectedEnemy();
            if (targetObj != null)
            {
                Vector2 direction = targetObj.transform.position - transform.position;
                targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            }
            projectile.InitializedProjectile(-1, gameObject, needRotate: true, rotation: targetAngle, spike: true);
        }
    }

    protected virtual GameObject DetectedEnemy()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 99f, enemyLayer);
        List<GameObject> list = new();
        foreach (Collider2D collider in colliders)
        {
            if (collider.TryGetComponent(out BaseCharacter character))
            {
                // 绝对免疫判定
                if (collider.CompareTag("AbsoluteImmunity"))
                    continue;

                list.Add(character.gameObject);
            }
        }
        float minDistance = Mathf.Infinity, minDoorDistance = Mathf.Infinity;
        GameObject nearDoorTarget = null, nearTransfromTarget = null;
        foreach (var obj in list)
        {
            if (obj.transform.position.x < 1.28f)
            {
                // 离家门的距离
                float doorDistance = obj.transform.position.x + 3.5f;
                if (doorDistance < minDoorDistance)
                {
                    nearDoorTarget = obj;
                    minDoorDistance = doorDistance;
                }
            }
            else
            {
                float distance = Vector2.Distance(obj.transform.position, transform.position);
                if (distance < minDistance)
                {
                    nearTransfromTarget = obj;
                    minDistance = distance;
                }
            }
        }
        if (minDoorDistance != Mathf.Infinity && nearDoorTarget != null)
            return nearDoorTarget;
        else if (nearTransfromTarget != null)
            return nearTransfromTarget;
        else
            return null;
    }

    protected override int DamageCalculate(int damage)
    {
        damage = base.DamageCalculate(damage);
        return damage > 50 ? 50 : damage;
    }
}
