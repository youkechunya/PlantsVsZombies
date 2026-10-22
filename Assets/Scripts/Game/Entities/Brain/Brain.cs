using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Brain : MonoBehaviour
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
            StartCoroutine(AutoCollector());
        }
    }

    IEnumerator AutoCollector()
    {
        yield return new WaitForSeconds(0.5f);
        Collect();
    }

    private void Collect()
    {
        AudioManager.Instance.sfxPool.PlaySFX("points");
        transform.DOMove(SunManager.Instance.BankCollectorPos, 1f).OnComplete(() =>
        {
            SunManager.Instance.Sun += brainValue;
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }).SetLink(gameObject);
        transform.DOScale(new Vector3(0, 0, 0), 1f).SetLink(gameObject);
    }
}
