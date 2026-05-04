using UnityEngine;

public class GasterBlasterLighting : MonoBehaviour
{
    public GameObject shooter;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out BaseZombie zombie))
        {
            zombie.TakeDamage(shooter, 10, transform.position,false,true);
        }
    }
}
