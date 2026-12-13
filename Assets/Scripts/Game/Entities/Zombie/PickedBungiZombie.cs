using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickedBungiZombie : BaseZombie
{
    [SerializeField] private GameObject cord;

    protected float moveSpeed = 1f;
    protected Coroutine grabCoroutine;
    protected Vector3Int cellPosition;

    private Coroutine startActionCoroutine;

    protected override void WaitingEvent()
    {
        animator.SetTrigger("Idle");
    }

    protected override void StartEvent()
    {
        bungi = true;
        if (startActionCoroutine != null)
            StopCoroutine(startActionCoroutine);
        startActionCoroutine = StartCoroutine(StartAction());
    }

    private IEnumerator StartAction()
    {
        yield return null;
        transform.DOKill();
        animator.Rebind();
        GrabPlant();
    }

    private void GrabPlant()
    {
        List<Vector3Int> plants = new();
        Vector3Int cell;

        int top = LevelManager.Instance.levelConfig.gridConfig.grids[belongMap].topLeftCorner.x;
        int bottom = LevelManager.Instance.levelConfig.gridConfig.grids[belongMap].bottomRightCorner.x;
        int left = LevelManager.Instance.levelConfig.gridConfig.grids[belongMap].topLeftCorner.y;
        int right = LevelManager.Instance.levelConfig.gridConfig.grids[belongMap].bottomRightCorner.y;

        for (int i = left; i <= right; i++)
        {
            for (int j = top; j <= bottom; j++)
            {
                cell = new Vector3Int(i, j);
                if (GridManager.Instance.ExistAnyPlant(cell))
                    plants.Add(cell);
            }
        }
        if (plants.Count > 0)
        {
            int randomX = Random.Range(0, plants.Count);
            cellPosition = plants[randomX];
            Row = cellPosition.y;
        }
        else
        {
            float randomX = Random.Range(-3f, 4.5f);
            Vector2 position = new Vector3(randomX, transform.position.y);
            cellPosition = GridManager.grid.WorldToCell(position);
        }
        Vector3 moveToPosition = GridManager.GetCellCenterWorld(cellPosition) + spawnOffset;
        if (LevelManager.Instance.levelConfig.mapConfig.maps[belongMap].onRoof)
        {
            float y = Util.CalculateRoofYOffset(moveToPosition.x, Row - 1, roofExtraOffset);
            moveToPosition.y = y;
        }
        Vector3 targetPosition = moveToPosition + new Vector3(0, 9);
        transform.position = targetPosition;
        // 蹦极下落
        transform.DOMove(moveToPosition, 2f).OnComplete(() =>
        {
            animator.SetTrigger("Idle");
        }).SetLink(gameObject);
    }

    public void Move()
    {
        BasePlant plant = GridManager.Instance.GetPlant(cellPosition);
        if (plant != null)
        {
            plant.Pause = true;
            plant.transform.DOMoveY(9, 1f).OnComplete(() =>
            {
                plant.InstantDead(gameObject);
            }).SetLink(gameObject);
        }
        transform.DOMoveY(9, 1f).OnComplete(() =>
        {
            InstantDead(gameObject);
        }).SetLink(gameObject);
    }

    public void Grab()
    {
        if (Util.HasParameter(animator, "Grab"))
            animator.SetTrigger("Grab");
    }

    protected override void Update()
    {
        base.Update();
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

    protected override void DeadEvent()
    {
        LastZombieDieEvent?.Invoke(gameObject);
        if (gameObject.activeInHierarchy)
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
