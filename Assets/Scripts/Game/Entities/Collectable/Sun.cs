using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Sun : Collectable
{
    [SerializeField] private int sunValue;
    public int SunValue
    {
        get { return sunValue; }
        set
        {
            sunValue = value;
            transform.localScale = Vector3.zero;
            transform.DOScale(Vector3.one * Mathf.Min((float)sunValue / 25.0f, 0.8f), 0.5f).SetLink(gameObject);
            if (GlobalManager.Instance.autoCollect)
                StartCoroutine(AutoCollector());
        }
    }

    IEnumerator AutoCollector()
    {
        yield return new WaitForSeconds(0.5f);
        Collect();
    }

    protected override bool Collect()
    {
        if (!base.Collect())
            return false;

        if (LevelRecorder.Instance.plantCommander == null)
        {
            AudioManager.Instance.sfxPool.PlaySFX("points");
            transform.DOMove(SunManager.Instance.bankCollector.position, 1f).OnComplete(() =>
            {
                SunManager.Instance.Sun += sunValue;
                GameEvents.OnReturnToPool(gameObject.name, gameObject);
            }).SetLink(gameObject);
            transform.DOScale(Vector3.zero, 1f).SetLink(gameObject);
        }
        else
        {
            transform.DOMove(SunManager.Instance.bankCollector.position, 1f).OnComplete(() =>
            {
                LevelRecorder.Instance.plantCommander.sun += sunValue;
                GameEvents.OnReturnToPool(gameObject.name, gameObject);
            }).SetLink(gameObject);
            transform.DOScale(Vector3.zero, 1f).SetLink(gameObject);
        }
        return true;
    }
}
