using System.Text;
using TMPro;
using UnityEngine;

public class LevelInfo : MonoBehaviour
{
    [SerializeField] private GameObject board;
    // 内容
    [SerializeField] private TMP_Text content;

    public void InitializedContent(TaskBrief taskBrief)
    {
        if (taskBrief == null)
            return;
        if (taskBrief.tasks == null || taskBrief.tasks.Count == 0)
            return;

        StringBuilder stringBuilder = new();
        stringBuilder.Append(taskBrief.mainText);
        stringBuilder.Append('\n');
        if (taskBrief.tasks.Count > 1)
        {
            for (int i = 0; i < taskBrief.tasks.Count; i++)
            {
                stringBuilder.Append($"\n任务目标{Util.IntToChinese(i + 1)}：{taskBrief.tasks[i]}");
            }
        }
        else
        {
            stringBuilder.Append($"\n任务目标：{taskBrief.tasks[0]}");
        }
        content.text = stringBuilder.ToString();
    }

    public void ShowBoard()
    {
        GameEvents.OnGamePause?.Invoke();
        board.SetActive(true);
    }

    public void CloseBoard()
    {
        GameEvents.OnGameUnPause?.Invoke();
        board.SetActive(false);
    }
}
