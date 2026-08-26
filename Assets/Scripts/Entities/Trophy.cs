using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class Trophy : MonoBehaviour
{
    public Action OnLevelCompletedEvent;

    [SerializeField] private GameObject awardRays;
    [SerializeField] private GameObject awardPickUpGrow;
    [SerializeField] private GameObject white;

    bool trigger;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (trigger)
            return;
        if (collision.CompareTag("Cursor"))
        {
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                trigger = true;
                transform.DOMove(new Vector3(0, 0, 0), 4f);
                awardPickUpGrow.transform.DOScale(new Vector3(30, 30, 30), 6f);
                awardRays.transform.DOScale(new Vector3(25, 25, 25), 6f);
                awardRays.transform.DORotate(new Vector3(0, 0, 1800), 6f, RotateMode.LocalAxisAdd);
                AudioManager.Instance.sfxPool.PlaySFX("winmusic");
                StartCoroutine(WinGame());
            }
        }
    }

    IEnumerator WinGame()
    {
        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.MissionAccomplished);
        yield return new WaitForSeconds(4);
        white.transform.DOScale(new Vector3(50, 50, 50), 4f);
        yield return new WaitForSeconds(3);
        OnLevelCompletedEvent?.Invoke();
        CameraEvents.OnResetCameraPosition?.Invoke();
        GameEvents.OnReturnToMenu?.Invoke();
    }
}
