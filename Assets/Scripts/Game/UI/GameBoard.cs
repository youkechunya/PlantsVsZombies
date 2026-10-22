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
            // 判断左右边界
            if (value < 0 || value > Mathf.FloorToInt((levelList.Count - 1) / 18))
                return;

            // 如果是冒险窗口
            if (boardType == BoardType.Advantage)
            {
                // 如果超过解锁关卡总数的值则跳过
                if (value > Mathf.FloorToInt((GlobalManager.Instance.unlockAdvantageLevel - 1) / 18))
                    return;
            }

            currentPage = value;

            if (lastPageButton != null && nextPageButton != null)
            {
                if (value == 0)
                    lastPageButton.SetActive(false);
                else
                    lastPageButton.SetActive(true);
                if (value == Mathf.FloorToInt((levelList.Count - 1) / 18))
                    nextPageButton.SetActive(false);
                else
                    nextPageButton.SetActive(true);
            }

            // 遍历关卡列表先隐藏所有关卡
            for (int i = 0; i < levelList.Count; i++)
                {
                    if (levelList[i] != null)
                    {
                        levelList[i].SetActive(false);
                    }
                }

            // 单独显示当前页面的 18 个关卡
            for (int i = 0; i < 18; i++)
            {
                int index = i + currentPage * 18;
                
                if (index >= levelList.Count)
                    return;

                // 跳过不存在的关卡
                if (levelList[index] == null)
                    return;

                // 只显示冒险中已解锁的关卡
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

    [SerializeField] private GameObject lastPageButton;
    [SerializeField] private GameObject nextPageButton;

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
