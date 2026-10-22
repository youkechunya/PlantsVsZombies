using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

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
                transform.DOMove(new Vector3(0, 0, 0), 4f).SetLink(gameObject);
                awardPickUpGrow.transform.DOScale(new Vector3(30, 30, 30), 6f).SetLink(gameObject);
                awardRays.transform.DOScale(new Vector3(25, 25, 25), 6f).SetLink(gameObject);
                awardRays.transform.DORotate(new Vector3(0, 0, 1800), 6f, RotateMode.LocalAxisAdd).SetLink(gameObject);
                AudioManager.Instance.sfxPool.PlaySFX("winmusic");
                StartCoroutine(WinGame());
            }
        }
    }

    IEnumerator WinGame()
    {
        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.MissionAccomplished);
        yield return new WaitForSeconds(4);
        white.transform.DOScale(new Vector3(50, 50, 50), 4f).SetLink(gameObject);
        yield return new WaitForSeconds(3);
        OnLevelCompletedEvent?.Invoke();
        if (LevelManager.Instance.levelConfig.nextLevelConfig == null)
            GameEvents.OnReturnToMenu?.Invoke();
        else
        {
            LevelPackage levelPackage = GlobalManager.Instance.currentLevelPackage;
            levelPackage.levelConfig = LevelManager.Instance.levelConfig.nextLevelConfig;
            SceneManager.LoadSceneAsync(LoadingManager.GAME);
        }
    }
}
