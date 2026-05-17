using DG.Tweening;
using System.Collections;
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

        if (row != character.row)
            return;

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

            int randomSound = Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX($"squash_hmm{randomSound}");
        if (direction.x < 0)
            animator.SetTrigger("SeeLeft");
        else
            animator.SetTrigger("SeeRight");
        yield return new WaitForSeconds(1.26f / masterSpeed);
        coll.enabled = false;
        Vector2 jumpPos = transform.position;
        jumpPos.x += offset - 0.7f;
        jumpPos.y += 1f;
        transform.DOMove(jumpPos, 0.1f);
        yield return new WaitForSeconds(0.4f / masterSpeed);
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
        boomConfig.isCharred = false;
        boomConfig.isJalapeno = false;
        boomConfig.damage = 1800;
        boomConfig.row = row;
        boomConfig.BoomRadius = 0.3f;
    }

    public void ReturnPool()
    {
        if (lilyPad != null)
        {
            lilyPad.RemoveFromLilyPad();
        }
        // 停止当前所有协程
        StopAllCoroutines();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);

        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && cellPosition != null)
        {
            GridManager.Instance.UpdatePlantGrid(cellPosition, 1, null);
        }
        if (beforePlaceScript == null)
        {
            Debug.Log("警告！预放置脚本丢失！！！");
            return;
        }

        // 重新启用预放置脚本
        beforePlaceScript.enabled = true;

        float percent = Random.Range(0.0f, 100.0f);
        if (percent < resurrectPercent)
        {
            GameObject plant = ObjectPool.Instance.GetFromPool(name);
            plant.GetComponent<BeforePlace>().PlacePosition(cellPosition);
        }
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
