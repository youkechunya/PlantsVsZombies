using UnityEngine;

public class SideBar : MonoBehaviour
{
    [SerializeField] private RectTransform buildingList;
    [SerializeField] private RectTransform trainingList;

    public void ShowBuildingList()
    {
        buildingList.anchoredPosition = new Vector2(0, 0);
        trainingList.anchoredPosition = new Vector2(9999, 9999);
    }

    public void ShowTrainingList()
    {
        buildingList.anchoredPosition = new Vector2(9999, 9999);
        trainingList.anchoredPosition = new Vector2(0, 0);
    }
}
