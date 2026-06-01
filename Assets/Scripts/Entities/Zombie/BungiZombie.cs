using DG.Tweening;
using System.Collections;
using UnityEngine;

public class BungiZombie : BaseZombie
{
    [SerializeField] private GameObject cord;
    [SerializeField] private GameObject target;
    private GameObject targetObj;

    protected float moveSpeed = 1f;
    protected float stayingTime = 3f;
    protected Coroutine grabCoroutine;
    protected Vector3Int cellPosition;

    protected override void WaitingEvent()
    {
        animator.SetTrigger("Idle");
    }

    protected override void StartEvent()
    {
        animator.Rebind();
        float randomX = Random.Range(-3f, 4.5f);
        Vector2 position = new Vector3(randomX, transform.position.y);
        cellPosition = GridManager.grid.WorldToCell(position);
        cellPosition.x = Mathf.Clamp(cellPosition.x, -6, 2);
        cellPosition.y = Mathf.Clamp(cellPosition.y, -3, 1);
        Vector3 moveToPosition = GridManager.grid.GetCellCenterWorld(cellPosition) + spawnOffset;
        if (LevelManager.Instance.levelConfig.mapType == MapType.Roof)
        {
            float y = Util.CalculateRoofYOffset(moveToPosition.x, row, roofExtraOffset);
            moveToPosition.y = y;
        }
        Vector3 targetPosition = moveToPosition + new Vector3(0, 9);
        targetObj = ObjectPool.Instance.GetFromPool(target.name);
        targetObj.transform.position = targetPosition;
        transform.position = targetPosition;
        targetObj.transform.DOMove(moveToPosition + new Vector3(0, -0.7f), 0.5f).OnComplete(() =>
        {
            transform.DOMove(moveToPosition, 2f).OnComplete(() =>
            {
                animator.SetTrigger("Idle");
                grabCoroutine = StartCoroutine(Grab());
            });
        });
    }

    public void Move()
    {
        BasePlant plant = GridManager.Instance.GetCellPlant(cellPosition);
        if (plant != null)
        {
            plant.Buttering = true;
            plant.transform.DOMoveY(9, 1f).OnComplete(() =>
            {
                plant.InstantDead();
                GameEvents.OnReturnToPool(targetObj.name, targetObj);
            });
        }
        transform.DOMoveY(9, 1f).OnComplete(() =>
        {
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        });
    }

    private IEnumerator Grab()
    {
        yield return new WaitForSeconds(stayingTime);
        if (Util.HasParameter(animator, "Grab"))
            animator.SetTrigger("Grab");
    }

    protected override void Update()
    {
        healthBar.SetActive(GlobalManager.Instance.showHealthBar);
        if (!elite)
            return;

        if (currentRecoverTime > 0f)
        {
            currentRecoverTime -= Time.deltaTime;
            return;
        }
        Health += eliteRecoverPerTime;
        currentRecoverTime = eliteRecoverDuration;
    }
}
