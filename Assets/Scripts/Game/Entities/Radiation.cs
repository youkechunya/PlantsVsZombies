using System.Collections.Generic;
using UnityEngine;

public class Radiation : MonoBehaviour
{
    public float existTime = 10f;
    public float currentTime = 10f;

    private readonly float checkRadius = 1.4f;

    private void OnEnable()
    {
        currentTime = existTime;
    }

    private void Update()
    {
        if (currentTime > 0f)
        {
            currentTime -= Time.deltaTime;
            UpdateRadiationEffect();
        }
        else
        {
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
    }

    private void UpdateRadiationEffect()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, checkRadius);

        for (int i = 0; i < hitColliders.Length; i++)
        {
            if (hitColliders[i].TryGetComponent(out BaseCharacter character))
            {
                character.buffManager.AddBuff(BuffType.Radiation, null);
            }
        }
    }
}
