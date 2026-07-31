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

    protected override void Initialized()
    {
        eachSunCost = 15;
        transform.localScale = new Vector3(0.36f, 0.36f, 0.36f);
        OnFearEvent += OnFear;
        OnFearReliefEvent += OnFearRelief;
        base.Initialized();
    }

    protected override void Update()
    {
        if (shroom.IsSleeping)
            return;

        base.Update();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        OnFearEvent -= OnFear;
        OnFearReliefEvent -= OnFearRelief;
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
            if (randomType >= 15f)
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
            Util.SpawnSun(ObjectManager.Instance.sun, transform.position, eachSunCost);
            veterancySystem.Experiment += (int)(eachSunCost * 0.6f);
        }
    }

    private void SpecialSun()
    {
        int randomSun = Random.Range(1, unLockSunCount);
        GameObject sun = Util.SpawnSun(sunList[randomSun], transform.position, eachSunCost);
        sun.GetComponent<SpecialSun>().enemyLayer = enemyLayer;
        sun.GetComponent<SpecialSun>().Spawner = gameObject;
    }

    private IEnumerator GrowAnimation()
    {
        animator.SetTrigger("Grow");
        eachSunCost = 25;
        yield return new WaitForSeconds(1.5f);
        transform.DOScale(new Vector3(0.6f, 0.6f, 0.6f), 1f);
        transform.DOMoveY(transform.position.y + 0.1f, 1f);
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

    protected AttributeModifier fearModifier = new(-0.25f, ModifierType.Percent, null);
    protected AttributeModifier fearDamageModifier = new(-0.25f, ModifierType.Add, null);

    protected virtual void OnFear()
    {
        damage.AddModifier(fearModifier);
        damageMultiplier -= 0.25f;
    }

    protected virtual void OnFearRelief()
    {
        damage.RemoveModifier(fearModifier);
        damageMultiplier += 0.25f;
    }

}
