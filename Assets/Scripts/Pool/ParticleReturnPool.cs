using UnityEngine;

public class ParticleReturnPool : MonoBehaviour
{
    private void OnDisable()
    {
        if (transform.parent != null && !transform.parent.gameObject.activeInHierarchy)
            return;
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
