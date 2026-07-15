using UnityEngine;

public class ParticleReturnPool : MonoBehaviour
{
    private void OnDisable()
    {
        ParticlePool.Instance.ReturnPool(gameObject.name, gameObject);
    }
}
