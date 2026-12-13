using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/RedAlert2/TaskBrief")]
public class TaskBrief : ScriptableObject
{
    [Serializable]
    public class PlotPoint
    {
        [Header("显示文本的波数")]
        public int showWave;
        [Header("剧情内容")]
        public List<string> plot;
    }

    [Header("地点")]
    public string location;

    [Header("时间")]
    public string date;

    [Header("剧情")]
    [TextArea(4, 8)]
    public string mainText;

    [Header("任务目标")]
    public List<string> tasks;

    [Header("剧情节点")]
    public List<PlotPoint> plotPoints;
}
