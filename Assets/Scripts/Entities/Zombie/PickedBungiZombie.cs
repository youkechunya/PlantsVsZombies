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
        for (int i = -6; i <= -2; i++)
        {
            for (int j = -3; j <= 1; j++)
            {
                cell = new Vector3Int(i, j);
                if (GridManager.Instance.GetCellAnyPlant(cell))
                    plants.Add(cell);
            }
        }
        if (plants.Count > 0)
        {
            int randomX = Random.Range(0, plants.Count);
            cellPosition = plants[randomX];
            row = LevelManager.Instance.totalRow - cellPosition.y - 4;
        }
        else
        {
            float randomX = Random.Range(-3f, 4.5f);
            Vector2 position = new Vector3(randomX, transform.position.y);
            cellPosition = GridManager.grid.WorldToCell(position);
            cellPosition.x = Mathf.Clamp(cellPosition.x, -6, -2);
            cellPosition.y = Mathf.Clamp(cellPosition.y, -3, 1);
        }
        Vector3 moveToPosition = GridManager.grid.GetCellCenterWorld(cellPosition) + spawnOffset;
        if (LevelManager.Instance.levelConfig.mapType == MapType.RoofDay || LevelManager.Instance.levelConfig.mapType == MapType.RoofNight)
        {
            float y = Util.CalculateRoofYOffset(moveToPosition.x, row - 1, roofExtraOffset);
            moveToPosition.y = y;
        }
        Vector3 targetPosition = moveToPosition + new Vector3(0, 9);
        transform.position = targetPosition;
        // ±Ä¼«ÏÂÂä
        transform.DOMove(moveToPosition, 2f).OnComplete(() =>
        {
            animator.SetTrigger("Idle");
        });
    }

    public void Move()
    {
        BasePlant plant = GridManager.Instance.GetCellAnyPlant(cellPosition);
        if (plant != null)
        {
            plant.Buttering = true;
            plant.transform.DOMoveY(9, 1f).OnComplete(() =>
            {
                plant.InstantDead();
            });
        }
        transform.DOMoveY(9, 1f).OnComplete(() =>
        {
            InstantDead();
        });
    }

    public void Grab()
    {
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

    protected override void DeadEvent()
    {
        LastZombieDieEvent?.Invoke(gameObject);
        if (gameObject.activeInHierarchy)
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
