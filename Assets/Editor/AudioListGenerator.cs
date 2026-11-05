using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class AudioListGenerator : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        string root = Path.Combine(Application.dataPath, "StreamingAssets/Audio");
        if (!Directory.Exists(root))
        {
            Debug.LogWarning("Audio 文件夹不存在，跳过清单生成");
            return;
        }

        string[] files = Directory.GetFiles(root, "*.*", SearchOption.AllDirectories);
        StringBuilder sb = new();

        foreach (string f in files)
        {
            string ext = Path.GetExtension(f).ToLower();
            if (ext != ".mp3" && ext != ".wav" && ext != ".ogg") continue;

            // 相对 Audio 根目录的路径，统一用 /
            string relative = Path.GetRelativePath(root, f).Replace('\\', '/');
            sb.AppendLine(relative);
        }

        string listPath = Path.Combine(root, "AudioList.txt");
        File.WriteAllText(listPath, sb.ToString());
        AssetDatabase.Refresh();
        Debug.Log($"AudioList.txt 已更新，共 {sb.ToString().Split('\n').Length - 1} 条");
    }
}
