using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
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
    public Vector3Int CellPosition
    {
        get { return cellPosition; }
        set
        {
            cellPosition = value;
        }
    }

    [SerializeField] private List<ZombieData> spawnableNormalZombies;
    [SerializeField] private List<ZombieData> spawnableEliteZombies;

    public BaseZombie spawnZombie;

    private Coroutine startActionCoroutine;

    private readonly string[] appearSound = new string[3] { "bungee_scream1", "bungee_scream2", "bungee_scream3" };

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
        int randomSound = Random.Range(0, appearSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(appearSound[randomSound]);
        if (PlayerSpawn)
            GrabPlant();
        else
        {
            int randomAction = Random.Range(0, upgradeCount + 2);
            switch (randomAction)
            {
                case 0:
                    GrabPlant();
                    break;
                case 1:
                    SpawnZombie(spawnableNormalZombies, false);
                    break;
                case 2:
                    SpawnZombie(spawnableEliteZombies, false);
                    break;
                case 3:
                    SpawnZombie(spawnableNormalZombies, true);
                    break;
            }
        }
    }

    private void GrabPlant()
    {
        if (!PlayerSpawn)
        {
            List<Vector3Int> plants = new();
            Vector3Int cell;
            for (int i = 0; i <= 8; i++)
            {
                for (int j = 0; j <= 4; j++)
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
        }
        Vector3 moveToPosition = GridManager.GetCellCenterWorld(cellPosition) + spawnOffset;
        if (LevelManager.Instance.levelConfig.mapConfig.maps[belongMap].onRoof)
        {
            float y = Util.CalculateRoofYOffset(moveToPosition.x, Row, roofExtraOffset);
            moveToPosition.y = y;
        }
        Vector3 targetPosition = moveToPosition + new Vector3(0, 9);
        targetObj = ObjectPool.Instance.GetFromPool(target.name);
        targetObj.GetComponent<SpriteRenderer>().sortingOrder = Row * Util.eachRowSortingOrder;
        targetObj.transform.position = targetPosition;
        transform.position = targetPosition;
        // 标靶下落
        targetObj.transform.DOMove(moveToPosition + new Vector3(0, -0.7f), 0.5f).OnComplete(() =>
        {
            int random = Random.Range(1, 4);
            AudioManager.Instance.sfxPool.PlaySFX($"bungee_scream{random}");
            // 蹦极下落
            transform.DOMove(moveToPosition, 2f).OnComplete(() =>
            {
                animator.SetTrigger("Idle");
                if (gameObject.activeInHierarchy)
                    grabCoroutine = StartCoroutine(Grab());
            }).SetLink(gameObject);
        }).SetLink(gameObject);
    }

    private void SpawnZombie(List<ZombieData> zombieDatas, bool explosion)
    {
        if (!PlayerSpawn)
        {
            float randomX = Random.Range(2f, 4.5f);
            Vector2 position = new Vector3(randomX, transform.position.y);
            cellPosition = GridManager.grid.WorldToCell(position);
        }
        Vector3 moveToPosition = GridManager.GetCellCenterWorld(cellPosition) + spawnOffset;
        if (LevelManager.Instance.levelConfig.mapConfig.maps[belongMap].onRoof)
        {
            float y = Util.CalculateRoofYOffset(moveToPosition.x, Row, roofExtraOffset);
            moveToPosition.y = y;
        }
        Vector3 targetPosition = moveToPosition + new Vector3(0, 9);
        targetObj = ObjectPool.Instance.GetFromPool(target.name);
        targetObj.GetComponent<SpriteRenderer>().sortingOrder = Row * Util.eachRowSortingOrder;
        targetObj.transform.position = targetPosition;
        transform.position = targetPosition;
        int randomZombie = Random.Range(0, zombieDatas.Count);
        string zombieName = zombieDatas[randomZombie].name;
        if (explosion) zombieName = ZombieType.JackboxZombie.ToString();
        GameObject zombie = ObjectPool.Instance.GetFromPool(zombieName);
        spawner.OnSpawnNewZombie(zombie);
        zombie.transform.position = transform.position;
        spawnZombie = zombie.GetComponent<BaseZombie>();
        spawnZombie.bungi = true;
        spawnZombie.WaitingStart = true;
        spawnZombie.OriginRank = veterancySystem.Rank;
        spawnZombie.Row = Row;
        spawnZombie.UpdateSortingLayer();
        if (explosion)
        {
            JackboxZombie jackbox = (JackboxZombie)spawnZombie;
            jackbox.explosionTime = 0;
        }
        // 标靶下落
        targetObj.transform.DOMove(moveToPosition + new Vector3(0, -0.7f), 0.5f).OnComplete(() =>
        {
            int random = Random.Range(1, 4);
            AudioManager.Instance.sfxPool.PlaySFX($"bungee_scream{random}");
            // 携带的僵尸下落
            if (LevelManager.Instance.levelConfig.mapConfig.maps[belongMap].onRoof)
            {
                zombie.transform.DOMove(moveToPosition + new Vector3(0.4f, -0.5f), 2f).SetLink(gameObject);
            }
            else
            {
                var offset = spawnZombie.zombieType switch
                {
                    ZombieType.JackboxZombie => new Vector3(-0.1f, -0.3f),
                    ZombieType.YetiZombie => new Vector3(-0.1f, 0.4f),
                    _ => new Vector3(0.3f, -0.8f),
                };
                zombie.transform.DOMove(moveToPosition + offset, 2f).SetLink(gameObject);
            }
            // 蹦极下落
            transform.DOMove(moveToPosition, 2f).OnComplete(() =>
                {
                    spawnZombie.WaitingStart = false;
                    // 蹦极回去
                    transform.DOMoveY(9, 0.5f).OnComplete(() =>
                    {
                        if (targetObj.activeInHierarchy)
                            GameEvents.OnReturnToPool(targetObj.name, targetObj);
                        InstantDead(gameObject);
                    }).SetLink(gameObject);
                }).SetLink(gameObject);
        }).SetLink(gameObject);
    }

    public override void BounceOff(GameObject caster)
    {
        if (spawnZombie != null)
        {
            spawnZombie.transform.DOKill();
            spawnZombie.StopAllCoroutines();

            if (!spawnZombie.IsDead)
            {
                spawnZombie.InstantDead(caster);
            }
            spawnZombie = null;
        }

        if (targetObj != null && targetObj.activeInHierarchy)
        {
            InstantDead(caster);
            targetObj = null;
        }
        base.BounceOff(caster);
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
            if (targetObj.activeInHierarchy)
                GameEvents.OnReturnToPool(targetObj.name, targetObj);
            InstantDead(gameObject);
        }).SetLink(gameObject);
    }

    private IEnumerator Grab()
    {
        yield return new WaitForSeconds(stayingTime);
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
        if (spawnZombie != null)
        {
            spawnZombie.WaitingStart = false;
            spawnZombie.bungi = false;
        }
        LastZombieDieEvent?.Invoke(gameObject);
        if (targetObj != null && targetObj.activeInHierarchy)
            GameEvents.OnReturnToPool(targetObj.name, targetObj);
        if (gameObject.activeInHierarchy)
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public override void InstantDead(GameObject attacker)
    {
        if (spawnZombie != null)
        {
            spawnZombie.WaitingStart = false;
            spawnZombie.bungi = false;
        }
        if (targetObj != null && targetObj.activeInHierarchy)
            GameEvents.OnReturnToPool(targetObj.name, targetObj);
        base.InstantDead(attacker);
    }
}
