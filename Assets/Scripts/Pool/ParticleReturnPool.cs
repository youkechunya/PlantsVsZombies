using UnityEngine;

public class ParticleReturnPool : MonoBehaviour
{
    private void OnDisable()
    {
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
