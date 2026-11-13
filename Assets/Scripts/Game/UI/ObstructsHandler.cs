using UnityEngine;
using UnityEngine.EventSystems;

public class ObstructsHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        SeedManager.Instance.FrontCanvas();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SeedManager.Instance.BehindCanvas();
    }
}
