using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class GameBoard : MonoBehaviour
{
    public List<GameObject> levelList = new();

    public BoardType boardType;

    [SerializeField] private int currentPage = 0;
    public int CurrentPage
    {
        get { return currentPage; }
        set
        {
            if (value < 0 || value > Mathf.FloorToInt((levelList.Count - 1) / 18))
                return;

            if (boardType == BoardType.Advantage)
            {
                if (value > Mathf.FloorToInt((GlobalManager.Instance.unlockAdvantageLevel - 1) / 18))
                    return;
            }

            currentPage = value;

            for (int i = 0; i < levelList.Count; i++)
            {
                if (levelList[i] != null)
                {
                    levelList[i].SetActive(false);
                }
            }

            for (int i = 0; i < 18; i++)
            {
                int index = i + currentPage * 18;
                if (index >= levelList.Count)
                    return;

                if (levelList[index] == null)
                    return;

                if (boardType == BoardType.Advantage)
                {
                    if (index < GlobalManager.Instance.unlockAdvantageLevel)
                        levelList[index].SetActive(true);
                }
                else
                    levelList[index].SetActive(true);
            }
        }
    }

    private void OnEnable()
    {
        CurrentPage = 0;
    }

    public void LastPage()
    {
        CurrentPage--;
    }

    public void NextPage()
    {
        CurrentPage++;
    }
}
