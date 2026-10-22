using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/RedAlert2/TaskBrief")]
public class TaskBrief : ScriptableObject
{
    [Header("剧情")]
    [TextArea(4, 8)]
    public string mainText;

    [Header("任务目标")]
    public List<string> tasks;
}
