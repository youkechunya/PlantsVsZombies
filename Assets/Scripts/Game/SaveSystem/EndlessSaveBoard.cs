using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EndlessSaveBoard : MonoBehaviour
{
    [SerializeField] private GameObject confirmOverrideDataBoard;
    [SerializeField] private GameObject setArchiveNameBoard;
    [SerializeField] private TMP_InputField archiveNameInput;

    [SerializeField] private List<TMP_Text> slotTitles = new();
    [SerializeField] private List<TMP_Text> completedFlags = new();

    private int pendingArchiveID;

    private void OnEnable()
    {
        pendingArchiveID = 0;
        if (confirmOverrideDataBoard != null)
            confirmOverrideDataBoard.SetActive(false);
        if (setArchiveNameBoard != null)
            setArchiveNameBoard.SetActive(false);

        RefreshSlots();
    }

    private int GetLevelID()
    {
        return LevelManager.Instance != null && LevelManager.Instance.levelConfig != null
            ? LevelManager.Instance.levelConfig.levelID
            : 0;
    }

    private void RefreshSlots()
    {
        int levelID = GetLevelID();

        for (int i = 0; i < EndlessSaveSystem.ArchiveCount; i++)
        {
            int archiveID = i + 1;

            if (i < slotTitles.Count && slotTitles[i] != null)
                slotTitles[i].text = levelID > 0
                    ? EndlessSaveSystem.GetArchiveTitle(levelID, archiveID)
                    : EndlessSaveSystem.EmptyArchiveName;

            if (i < completedFlags.Count && completedFlags[i] != null)
                completedFlags[i].text = levelID > 0
                    ? EndlessSaveSystem.GetFlagText(levelID, archiveID)
                    : string.Empty;
        }
    }

    /// <summary>
    /// 点了 SaveGame1~5，参数传 1~5
    /// </summary>
    public void SaveData(int archiveID)
    {
        if (archiveID <= 0 || archiveID > EndlessSaveSystem.ArchiveCount)
            return;

        int levelID = GetLevelID();
        if (levelID <= 0)
            return;

        pendingArchiveID = archiveID;

        // 就是从这个存档读出来的：直接存回去，不改名也不弹窗
        if (GlobalManager.Instance.currentArchiveID == archiveID)
        {
            SaveArchive(archiveID, EndlessSaveSystem.GetArchiveTitle(levelID, archiveID));
            FinishSaveAndReturn();
            return;
        }

        if (EndlessSaveSystem.HasSave(levelID, archiveID))
            confirmOverrideDataBoard.SetActive(true);
        else
            OpenNameInput();
    }

    private void OpenNameInput()
    {
        if (confirmOverrideDataBoard != null)
            confirmOverrideDataBoard.SetActive(false);

        if (setArchiveNameBoard == null)
            return;

        int levelID = GetLevelID();

        if (archiveNameInput != null)
        {
            // 已有存档就把原名填进去，不改就是原名；空槽留空
            archiveNameInput.text = levelID > 0 && EndlessSaveSystem.HasSave(levelID, pendingArchiveID)
                ? EndlessSaveSystem.GetArchiveTitle(levelID, pendingArchiveID)
                : string.Empty;
        }

        setArchiveNameBoard.SetActive(true);
    }

    /// <summary>
    /// 输入名字 → 保存并返回主界面
    /// </summary>
    public void ConfirmArchiveName()
    {
        if (pendingArchiveID <= 0)
            return;

        string archiveName = archiveNameInput != null ? archiveNameInput.text.Trim() : string.Empty;
        SaveArchive(pendingArchiveID, archiveName);
        FinishSaveAndReturn();
    }

    private void SaveArchive(int archiveID, string archiveName)
    {
        int levelID = GetLevelID();
        if (levelID <= 0)
            return;

        if (string.IsNullOrWhiteSpace(archiveName))
            archiveName = $"存档{archiveID}";

        EndlessData data = EndlessSaveSystem.Capture();
        data.archiveName = archiveName;
        EndlessSaveSystem.Save(levelID, archiveID, data);

        GlobalManager.Instance.currentArchiveID = archiveID;
    }

    /// <summary>
    /// 确认覆盖：进改名界面，原名会预填好
    /// </summary>
    public void ConfirmOverride()
    {
        OpenNameInput();
    }

    public void FinishSaveAndReturn()
    {
        if (confirmOverrideDataBoard != null)
            confirmOverrideDataBoard.SetActive(false);
        if (setArchiveNameBoard != null)
            setArchiveNameBoard.SetActive(false);

        gameObject.SetActive(false);
        GameEvents.OnGameUnPause?.Invoke();
        GameEvents.OnReturnToMenu?.Invoke();
    }

    /// <summary>
    /// 取消：有关弹窗就关弹窗，否则关整个保存面板
    /// </summary>
    public void Cancel()
    {
        if (confirmOverrideDataBoard != null && confirmOverrideDataBoard.activeSelf)
        {
            confirmOverrideDataBoard.SetActive(false);
            pendingArchiveID = 0;
            return;
        }

        if (setArchiveNameBoard != null && setArchiveNameBoard.activeSelf)
        {
            setArchiveNameBoard.SetActive(false);
            pendingArchiveID = 0;
            return;
        }

        gameObject.SetActive(false);
    }
}
