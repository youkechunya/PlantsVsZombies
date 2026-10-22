using UnityEngine;

public class ChangeMap : MonoBehaviour
{
    public void Change()
    {
        if (LevelRecorder.Instance.CurrentMap < LevelManager.Instance.levelConfig.mapConfig.maps.Count - 1)
        {
            LevelRecorder.Instance.CurrentMap++;
        }
        else
        {
            LevelRecorder.Instance.CurrentMap = 0;
        }
    }
}
