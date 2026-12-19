using UnityEngine;
using UnityEngine.EventSystems;

public class ObstructsHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!LevelManager.Instance.IsStart)
            return;
        SeedManager.Instance.FrontCanvas();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!LevelManager.Instance.IsStart)
            return;
        SeedManager.Instance.BehindCanvas();
    }
}
