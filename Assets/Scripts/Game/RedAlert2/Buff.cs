using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class Buff : MonoBehaviour
{
    [SerializeField] private AnimationClip animate;

    /// <summary>
    /// 得buff者
    /// </summary>
    public BaseCharacter getBuffObj;
    [SerializeField] private PrizeType buffType;
    [SerializeField] private LayerMask getBuffLayer;

    [SerializeField] private Sprite buffImage;

    public LayerMask GetBuffLayer
    {
        get { return getBuffLayer; }
        set
        {
            getBuffLayer = value;
            switch (buffType)
            {
                case PrizeType.Armor:
                    Armor(GetBuffLayer);
                    break;
                case PrizeType.Firepower:
                    Firepower(GetBuffLayer);
                    break;
                case PrizeType.Healall:
                    Healall(GetBuffLayer);
                    break;
                case PrizeType.Money:
                    Money(GetBuffLayer);
                    break;
                case PrizeType.Speed:
                    Speed(GetBuffLayer);
                    break;
                case PrizeType.Veteran:
                    Veteran();
                    break;
            }
        }
    }

    [SerializeField] private GameObject sun;

    private void OnEnable()
    {
        StartCoroutine(ReturnToPool());
    }

    IEnumerator ReturnToPool()
    {
        yield return new WaitForSeconds(animate.length);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void Armor(LayerMask layerMask)
    {
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.armorUpgrade);

        string layer = Util.GetLayerMaskName(layerMask);
        if (layer == "Plant")
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitArmorUpgraded);
        }

        if (!getBuffObj.getArmor)
        {
            getBuffObj.getArmor = true;
            SetBuffGetter();
        }
    }

    private void Firepower(LayerMask layerMask)
    {
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.firepowerUpgrade);

        string layer = Util.GetLayerMaskName(layerMask);
        if (layer == "Plant")
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitFirePowerUpgraded);
        }

        if (!getBuffObj.GetFirepower)
        {
            getBuffObj.GetFirepower = true;
            SetBuffGetter();
        }
    }

    private void Healall(LayerMask layerMask)
    {
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.healAll);
        Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position, 99f, layerMask);
        foreach (var coll in colls)
        {
            if (coll.TryGetComponent<DamageableObject>(out var damageableObject))
                damageableObject.Health = (int)damageableObject.maxHealth.GetValue();
        }
    }

    private void Money(LayerMask layerMask)
    {
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.bonus);
        string layer = Util.GetLayerMaskName(layerMask);
        if (layer == "Plant")
        {
            int randomCount = Random.Range(6, 10);
            for (int i = 0; i < randomCount; i++)
            {
                GameObject sun = ObjectPool.Instance.GetFromPool(this.sun.name);
                sun.GetComponent<Sun>().SunValue = 25;
                sun.transform.position = transform.position;
            }
        }
        else if (layer == "Zombie")
        {
            LevelManager.Instance.zombieSpawner.getMoneyTimes++;
        }
    }

    private void Speed(LayerMask layerMask)
    {
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.speedUpgrade);

        string layer = Util.GetLayerMaskName(layerMask);
        if (layer == "Plant")
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitSpeedUpgraded);
        }

        if (!getBuffObj.GetSpeed)
        {
            getBuffObj.GetSpeed = true;
            SetBuffGetter();
        }
    }

    private void Veteran()
    {
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.promote);
        Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position, 1.2f);
        foreach (var coll in colls)
        {
            if (coll == null)
                continue;

            if (coll.TryGetComponent<VeterancySystem>(out var veterancySystem))
                veterancySystem.InstantUpgrade(1);
        }
    }

    private void SetBuffGetter()
    {
        Transform getter = getBuffObj.transform.Find("BuffGetter");
        if (getter == null) return;

        if (getter.Find(name) != null)
            return;

        GameObject icon = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        icon.transform.SetParent(getter, false);
        icon.GetComponent<Image>().sprite = buffImage;
    }
}
