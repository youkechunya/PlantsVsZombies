using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Brain : Collectable
{
    [SerializeField] private int brainValue;
    public int BrainValue
    {
        get { return brainValue; }
        set
        {
            brainValue = value;
            transform.localScale = Vector3.zero;
            transform.DOScale(Vector3.one * Mathf.Min((float)brainValue / 25.0f, 0.8f), 0.5f).SetLink(gameObject);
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

        AudioManager.Instance.sfxPool.PlaySFX("points");
        transform.DOMove(SunManager.Instance.bankCollector.position, 1f).OnComplete(() =>
        {
            SunManager.Instance.Sun += brainValue;
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }).SetLink(gameObject);
        transform.DOScale(new Vector3(0, 0, 0), 1f).SetLink(gameObject);
        return true;
    }
}
