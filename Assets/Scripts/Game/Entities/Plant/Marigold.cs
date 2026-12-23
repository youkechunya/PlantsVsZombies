using System.Collections.Generic;
using UnityEngine;

public class Marigold : SunFlower
{
    [SerializeField] private List<SeedData> seeds;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        cooldownMin = 46.6f;
        cooldownMax = 50f;
    }

    protected override void ProduceSun()
    {
        int randomSeed = Random.Range(0, seeds.Count);
        GameObject seed = LevelManager.Instance.InitialDisposableSeed(seeds[randomSeed], false);
        seed.transform.position = transform.position;
    }

}
