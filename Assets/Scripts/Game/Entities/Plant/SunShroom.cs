using DG.Tweening;
using System.Collections;
using UnityEngine;

public class SunShroom : SunFlower
{
    [SerializeField] private int produced;
    public int Produced
    {
        get { return produced; }
        set
        {
            produced = value;
            if (produced == 5)
            {
                StartCoroutine(GrowAnimation());
            }
        }
    }

    [SerializeField] private GameObject[] sunList;
    private int unLockSunCount = 1;

    private BaseShroom shroom;

    protected override void Awake()
    {
        shroom = GetComponent<BaseShroom>();
        if (shroom == null)
        {
            Debug.LogError("铸币又忘了加脚本啦！");
            return;
        }
        base.Awake();
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        eachSunCost = 15;
        transform.localScale = new Vector3(0.36f, 0.36f, 0.36f);
    }

    protected override void Update()
    {
        if (shroom.IsSleeping)
            return;

        base.Update();
    }

    protected override void ProduceSun()
    {
        Produced++;

        if (!Elite)
        {
            NormalSun();
        }
        else
        {
            float randomType = Random.Range(0.0f, 100.0f);
            if (randomType >= 10f)
            {
                NormalSun();
            }
            else
            {
                SpecialSun();
            }
        }
    }

    private void NormalSun()
    {
        for (int i = 0; i < produceCount; i++)
        {
            Util.SpawnSunOrBrain(ObjectName.Sun, transform.position, eachSunCost);
            veterancySystem.Experiment += (int)(eachSunCost * 0.6f);
        }
    }

    private void SpecialSun()
    {
        int randomSun = Random.Range(1, unLockSunCount);
        GameObject sun = Util.SpawnSunOrBrain(sunList[randomSun].name, transform.position, eachSunCost);
        sun.GetComponent<SpecialSun>().enemyLayer = enemyLayer;
        sun.GetComponent<SpecialSun>().Spawner = gameObject;
    }

    private IEnumerator GrowAnimation()
    {
        animator.SetTrigger("Grow");
        eachSunCost = 25;
        yield return new WaitForSeconds(1.5f);
        AudioManager.Instance.sfxPool.PlaySFX("plantgrow");
        transform.DOScale(new Vector3(0.6f, 0.6f, 0.6f), 1f).SetLink(gameObject);
        transform.DOMoveY(transform.position.y + 0.1f, 1f).SetLink(gameObject);
        yield return new WaitForSeconds(1f);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            produceCount = 2;
            unLockSunCount = 4;
            return;
        }
        if (upgradeCount == 0)
        {
            produceCount = 1;
            unLockSunCount = 1;
        }
        else if (upgradeCount == 1)
        {
            produceCount = 2;
        }
    }
}
