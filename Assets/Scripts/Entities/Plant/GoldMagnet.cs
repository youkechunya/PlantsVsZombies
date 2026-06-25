using DG.Tweening;
using UnityEngine;

public class GoldMagnet : BasePlant
{
    protected bool mouseFocus;
    [SerializeField] protected LayerMask seedLayer;
    protected int magnetCount = 0;

    [SerializeField] protected SeedData[] seedDataBase;

    protected float restDuration = 30f;
    protected float currentTime = 0f;
    protected bool resting;

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            return;
        }
        resting = false;
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (resting)
            return;
        if (collision.CompareTag("Cursor"))
        {
            if (!mouseFocus)
            {
                mouseFocus = true;
                UpdateLight(3f);
            }
            if (Input.GetMouseButtonDown(0))
            {
                ChangeState(PlantState.Action);
                GameObject shining = ParticlePool.Instance.GetFromPool("Shining");
                shining.transform.position = transform.position;
                AudioManager.Instance.sfxPool.PlaySFX("prize");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Cursor"))
        {
            mouseFocus = false;
            UpdateLight(1f);
        }
    }

    /// <summary>
    /// 吸取卡片（在动画机上调用）
    /// </summary>
    private void MagnetCard()
    {
        magnetCount = 0;
        DisposableSeed[] seeds = FindObjectsOfType<DisposableSeed>();
        foreach (var seed in seeds)
        {
            seed.transform.DOMove(transform.position, 0.5f).OnComplete(() =>
            {
                if (seed.isSpawning)
                    seed.currentPlantTip.Cancel();
                Destroy(seed.gameObject);
                magnetCount++;
            });
        }
    }

    /// <summary>
    /// 生成新卡片（在动画机上调用）
    /// </summary>
    private void SpawnNewSeed()
    {
        for (int i = 0; i < magnetCount; i++)
        {
            int randomSeed = Random.Range(0, seedDataBase.Length);
            int randomRank = 1;
            if (Elite)
                randomRank = Random.Range(1, 4);
            GameObject newSeed = LevelManager.Instance.InitialDisposableSeed(seedDataBase[randomSeed], randomRank, false);
            newSeed.transform.position = transform.position;
        }
        if (magnetCount != 0)
        {
            currentTime = restDuration;
            resting = true;
        }
        ChangeState(PlantState.Idle);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            restDuration = 12f;
            return;
        }
        if (upgradeCount == 0)
        {
            restDuration = 30f;
        }
        else if (upgradeCount == 1)
        {
            restDuration = 24f;
        }
    }
}
