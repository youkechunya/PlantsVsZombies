using System.Collections.Generic;
using UnityEngine;

public class Marigold : SunFlower
{
    [SerializeField] private List<SeedData> seeds;
    private float veteranProbability;
    private float eliteProbability;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        cooldownMin = 46.6f;
        cooldownMax = 50f;
    }

    protected override void ProduceSun()
    {
        int randomSeed = Random.Range(0, seeds.Count);
        float random = Random.Range(0.0f, 100.0f);
        int rank;
        if (random < eliteProbability)
            rank = 3;
        else if (random < veteranProbability)
            rank = 2;
        else
            rank = 1;
        GameObject seed = LevelManager.Instance.InitialDisposableSeed(seeds[randomSeed], rank, false);
        seed.transform.position = transform.position;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            veteranProbability = 75.0f;
            eliteProbability = 10.0f;
            return;
        }
        if (upgradeCount == 0)
        {
            veteranProbability = 9.9f;
            eliteProbability = 0.1f;
        }
        else if (upgradeCount == 1)
        {
            veteranProbability = 24f;
            eliteProbability = 1f;
        }
    }
}
