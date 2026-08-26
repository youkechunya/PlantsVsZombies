using System.Collections;
using UnityEngine;

public class Ice : MonoBehaviour
{
    public LineRenderer line;

    public float returnDuration;
    public float currentTime;
    public int row;

    private void Update()
    {
        currentTime += Time.deltaTime;

        if (currentTime > returnDuration)
        {
            for (int i = 0; i < LevelManager.Instance.levelConfig.gridConfig.Cols; i++)
            {
                GridManager.Instance.RemoveIce(new Vector3Int(i, LevelManager.Instance.totalRow - row - 1));
            }
            Destroy(gameObject);
        }
    }

    public void ResetTime() => currentTime = 0;
}
