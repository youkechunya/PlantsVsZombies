using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Sun : MonoBehaviour
{
    [SerializeField] private int sunValue;
    public int SunValue
    {
        get { return sunValue; }
        set
        {
            sunValue = value;
            transform.localScale = Vector3.one * Mathf.Min((float)sunValue / 25.0f, 0.8f);
            StartCoroutine(AutoCollector());
        }
    }

    IEnumerator AutoCollector()
    {
        yield return new WaitForSeconds(0.1f);
        Collect();
    }

    private void Collect()
    {
        AudioManager.Instance.sfxPool.PlaySFX("points");
        transform.DOMove(SunManager.Instance.BankCollectorPos, 1f).OnComplete(() =>
        {
            SunManager.Instance.Sun += sunValue;
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        });
        transform.DOScale(new Vector3(0, 0, 0), 1f);
    }
}
