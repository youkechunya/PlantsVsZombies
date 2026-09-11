using UnityEngine;

public class SideBar : MonoBehaviour
{
    [SerializeField] private GameObject buildingList;
    [SerializeField] private GameObject trainingList;

    public void ShowBuildingList()
    {
        buildingList.SetActive(true);
        trainingList.SetActive(false);
    }

    public void ShowTrainingList()
    {
        buildingList.SetActive(false);
        trainingList.SetActive(true);
    }
}
