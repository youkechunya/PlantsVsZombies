using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Squash : BasePlant
{
    private Collider2D coll;
    private bool attack;
    private float resurrectPercent = 0;

    protected override void Awake()
    {
        base.Awake();
        coll = GetComponent<Collider2D>();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        attack = false;
        coll.enabled = true;
        IsInvincible = false;
    }

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {
        // 获取范围内的僵尸
        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, 1.2f, enemyLayer);

        if (hit.collider == null)
        {
            hit = Physics2D.Raycast(transform.position, -transform.right, 0.5f, enemyLayer);
            if (hit.collider == null)
                return;
        }

        if (!hit.collider.TryGetComponent(out BaseCharacter character))
            return;

        if (character.IsDead)
            return;

        if (character.row == -1)
        {
            Jump(hit);
        }

        if (row != character.row)
            return;

        Jump(hit);
    }

    protected void Jump(RaycastHit2D hit)
    {
        if (!attack)
        {
            movable = false;
            attack = true;
            IsInvincible = true;
            StartCoroutine(Jump(hit.collider));
        }
    }

    private IEnumerator Jump(Collider2D collider)
    {
        Vector2 direction = (collider.transform.position - transform.position).normalized;

        float offset = collider.transform.position.x - transform.position.x + 0.1f;

        BaseZombie zombieType = collider.GetComponent<BaseZombie>();
        if (zombieType is DolphinriderZombie)
            offset += -1.7f;
        else if (zombieType is BobsledZombie)
            offset += 0.6f;
        else if (zombieType is FootballZombie)
            offset += 0.45f;
        else if (zombieType is JackboxZombie)
            offset += 0.4f;
        else if (zombieType is PaperZombie)
            offset += 0.35f;
        else if (zombieType is DiggerZombie)
            offset += 0.92f;
        else if (zombieType is BackupDancer)
            offset += 0.63f;
        else if (zombieType is GargantuarZombie)
            offset += 0.5f;
        else if (zombieType is LadderZombie)
            offset += 0.6f;

        int randomSound = Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX($"squash_hmm{randomSound}");
        if (direction.x < 0)
            animator.SetTrigger("SeeLeft");
        else
            animator.SetTrigger("SeeRight");
        yield return new WaitForSeconds(1.26f / masterSpeed.GetValue());
        coll.enabled = false;
        Vector2 jumpPos = transform.position;
        jumpPos.x += offset - 0.7f;
        jumpPos.y += 1f;
        transform.DOMove(jumpPos, 0.1f);
        yield return new WaitForSeconds(0.4f / masterSpeed.GetValue());
        animator.SetTrigger("Down");
        jumpPos.y -= 1f;
        transform.DOMove(jumpPos, 0.1f);
        AudioManager.Instance.sfxPool.PlaySFX("gargantuar_thump");
    }

    public void Attack()
    {
        GameObject boom = ObjectPool.Instance.GetFromPool("BoomTrigger");
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(0.3f, null, enemyLayer, new HashSet<int> { row }, isCharred: false, radiance: Radiance);
    }

    public void ReturnPool()
    {
        if (baseGroundPlant != null)
        {
            baseGroundPlant.RemoveFromBaseGroundPlant();
        }
        // 停止当前所有协程
        StopAllCoroutines();

        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && cellPosition != null)
        {
            GridManager.Instance.UpdateGridAfterRemove(this, cellPosition);
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }

        float percent = Random.Range(0.0f, 100.0f);
        if (percent < resurrectPercent)
        {
            GameObject plant = ObjectPool.Instance.GetFromPool(name);
            Util.DirectPlacement(plant, cellPosition,
                LevelManager.Instance.levelConfig.mapType == MapType.RoofDay || LevelManager.Instance.levelConfig.mapType == MapType.RoofNight);
        }
        if (baseGroundPlant != null)
            baseGroundPlant.RemoveFromBaseGroundPlant();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            resurrectPercent = 75f;
            return;
        }
        if (upgradeCount == 0)
        {
            resurrectPercent = 0f;
        }
        else if (upgradeCount == 1)
        {
            resurrectPercent = 30f;
        }
    }
}
