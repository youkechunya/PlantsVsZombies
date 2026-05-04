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
        AudioManager.Instance.adjutant.PlaySound("missionacompleted");

        yield return new WaitForSeconds(4);
        white.transform.DOScale(new Vector3(50, 50, 50), 4f);
        yield return new WaitForSeconds(3);
        OnLevelCompletedEvent?.Invoke();
        CameraEvents.OnResetCameraPosition?.Invoke();
        GameEvents.OnReturnToMenu?.Invoke();
    }

    public void StartSpawn(Vector3 summonPosition, Vector3 targetPosition)
    {
        transform.position = summonPosition;

        // 计算抛物线中点（上方偏移）
        Vector3 midPoint = (summonPosition + targetPosition) / 2;
        float yOffset = UnityEngine.Random.Range(0.2f, 0.5f);
        midPoint.y += yOffset;

        // 创建曲线路径
        Vector3[] path = new Vector3[] { summonPosition, midPoint, targetPosition };

        // 抛物线飞出
        transform.DOPath(path, 0.75f, PathType.CatmullRom)
            .SetEase(Ease.OutQuad);
    }
}
