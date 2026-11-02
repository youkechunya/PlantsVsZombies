using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Sun : MonoBehaviour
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

    protected bool cursorFocus;

    private void Update()
    {
        if (!cursorFocus)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Collect();
        }
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Cursor"))
            cursorFocus = true;
    }

    protected void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Cursor"))
        {
            cursorFocus = false;
        }
    }

    IEnumerator AutoCollector()
    {
        yield return new WaitForSeconds(0.5f);
        Collect();
    }

    private void Collect()
    {
        if (LevelRecorder.Instance.plantSpawner == null)
        {
            AudioManager.Instance.sfxPool.PlaySFX("points");
            transform.DOMove(SunManager.Instance.BankCollectorPos, 1f).OnComplete(() =>
            {
                SunManager.Instance.Sun += sunValue;
                GameEvents.OnReturnToPool(gameObject.name, gameObject);
            }).SetLink(gameObject);
            transform.DOScale(new Vector3(0, 0, 0), 1f).SetLink(gameObject);
        }
        else
        {
            transform.DOMove(SunManager.Instance.BankCollectorPos, 1f).OnComplete(() =>
            {
                LevelRecorder.Instance.plantSpawner.sun += sunValue;
                GameEvents.OnReturnToPool(gameObject.name, gameObject);
            }).SetLink(gameObject);
            transform.DOScale(new Vector3(0, 0, 0), 1f).SetLink(gameObject);
        }
    }
}
