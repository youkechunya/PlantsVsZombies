using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelChanger : LevelMechanism
{
    [Header("切换的关卡信息")]
    [SerializeField] protected LevelConfig levelConfig;

    private Coroutine changeAnimationCoroutine;

    protected override void MechanismEvent()
    {
        if (changeAnimationCoroutine != null)
            StopCoroutine(changeAnimationCoroutine);
        changeAnimationCoroutine = StartCoroutine(ChangeAnimation());
    }

    private IEnumerator ChangeAnimation()
    {
        bool done = false;
        ScreenFader.Instance.FadeToBlack(() => done = true);

        while (!done)
            yield return null;

        GlobalManager global = GlobalManager.Instance;
        global.pendingSwitch = true;
        global.pendingLevelConfig = levelConfig;
        global.carriedSun = SunManager.Instance.Sun;

        global.carriedSeeds = new List<SeedData>();
        for (int i = 0; i < SeedManager.Instance.selectedSeedList.Count; i++)
        {
            Seed seed = SeedManager.Instance.selectedSeedList[i];
            if (seed != null)
                global.carriedSeeds.Add(seed.seedData);
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
