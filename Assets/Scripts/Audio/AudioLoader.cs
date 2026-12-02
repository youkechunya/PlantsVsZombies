using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AudioLoader : MonoBehaviour
{
    public static bool IsReady { get; private set; } = false;
    public float Progress { get; private set; }
    public bool IsDone { get; private set; }

    [SerializeField] private string audioLabel = "Audio";

    private AsyncOperationHandle<IList<AudioClip>> loadHandle;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator LoadAllAudio()
    {
        IsReady = false;
        IsDone = false;
        Progress = 0f;

        // 使用 Label 进行批量异步加载
        loadHandle = Addressables.LoadAssetsAsync<AudioClip>(
            audioLabel,
            null,
            true  // true 表示如果某个资源加载失败，整体也继续
        );

        // 等待加载完成，同时更新进度
        while (!loadHandle.IsDone)
        {
            Progress = loadHandle.PercentComplete;
            yield return null;
        }

        if (loadHandle.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log($"Addressables 成功加载了 {loadHandle.Result.Count} 个音频。");

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.InitializedAudio(loadHandle.Result);
            }
        }
        else
        {
            Debug.LogError("Addressables 音频加载失败！");
        }

        Progress = 1f;
        IsReady = true;
        IsDone = true;
    }

    // 释放资源，否则内存泄漏
    private void OnDestroy()
    {
        if (loadHandle.IsValid() && !Application.isPlaying)
        {
            Addressables.Release(loadHandle);
        }
    }
}
