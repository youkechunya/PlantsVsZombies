using UnityEngine;

public class PlantController : MonoBehaviour
{
    BeforePlace beforePlaceScript;
    BasePlant plantScript;

    private void Awake()
    {
        beforePlaceScript = GetComponent<BeforePlace>();
        plantScript = GetComponent<BasePlant>();
    }

    private void OnEnable()
    {
        Initialized();
    }

    private void OnDisable()
    {
        Initialized();
    }

    private void Initialized()
    {
        beforePlaceScript.enabled = true;
        plantScript.enabled = false;
    }
}
