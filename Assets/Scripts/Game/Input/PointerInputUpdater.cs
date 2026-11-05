using UnityEngine;

[DefaultExecutionOrder(-500)]
public class PointerInputUpdater : MonoBehaviour
{
    private void Update()
    {
        PointerInput.Tick();
    }
}
