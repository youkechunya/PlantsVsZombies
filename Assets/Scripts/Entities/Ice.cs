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
            for (int i = 0; i < 9; i++)
            {
                GridManager.Instance.RemoveIce(new Vector3Int(i - 6, LevelManager.Instance.totalRow - row - 4));
            }
            Destroy(gameObject);
        }
    }

    public void ResetTime() => currentTime = 0;
}
