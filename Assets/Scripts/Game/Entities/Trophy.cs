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

    [SerializeField] private GameObject canvas;

    bool trigger;

    private void Update()
    {
        if (trigger)
            return;

        // 只在按着的时候判定
        if (!PointerInput.Pressed)
            return;

        Camera cam = Camera.main;
        if (cam == null)
            return;

        Vector2 world = cam.ScreenToWorldPoint(PointerInput.Position);

        Collider2D[] hits = Physics2D.OverlapPointAll(world);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null)
                continue;

            // 碰撞体挂在子物体上也算
            if (!hits[i].transform.IsChildOf(transform))
                continue;

            PickUp();
            return;
        }
    }

    private void PickUp()
    {
        trigger = true;
        canvas.SetActive(true);
        Vector3 center = Vector3.zero;
        if (Camera.main != null)
        {
            center = Camera.main.transform.position;
            center.z = 0;
        }
        transform.DOMove(center, 4f).SetLink(gameObject);
        awardPickUpGrow.transform.DOScale(new Vector3(30, 30, 30), 6f).SetLink(gameObject);
        awardRays.transform.DOScale(new Vector3(25, 25, 25), 6f).SetLink(gameObject);
        awardRays.transform.DORotate(new Vector3(0, 0, 1800), 6f, RotateMode.LocalAxisAdd).SetLink(gameObject);
        AudioManager.Instance.bgmPlayer.StopMusic();
        if (LevelManager.Instance.levelConfig.bossList != null && LevelManager.Instance.levelConfig.bossList.Count != 0)
            AudioManager.Instance.sfxPool.PlaySFX("finalfanfare");
        else
            AudioManager.Instance.sfxPool.PlaySFX("winmusic");
        StartCoroutine(WinGame());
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
            LevelConfig next = LevelManager.Instance.levelConfig.nextLevelConfig;

            levelPackage.levelConfig = next;

            if (next.factionConfig != null)
                levelPackage.factionConfig = next.factionConfig;

            SceneManager.LoadSceneAsync(LoadingManager.GAME);
        }
    }
}
