using System.Collections.Generic;
using UnityEngine;

public class Radiation : MonoBehaviour
{
    public float existTime = 10f;
    public float currentTime = 10f;

    private readonly HashSet<BaseCharacter> affectedCharacters = new();
    private readonly float checkRadius = 1.4f;

    private void OnEnable()
    {
        currentTime = existTime;
        affectedCharacters.Clear();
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
                if (!affectedCharacters.Contains(character))
                {
                    AddCharacterEffect(character);
                }
            }
        }
    }

    private void AddCharacterEffect(BaseCharacter character)
    {
        affectedCharacters.Add(character);
        character.radiation = true;
        character.OnDebuffGetter += character.TryPoisoning;
        character.OnDebuffGetter?.Invoke(true);
        character.OnRadiationRemove += RemoveAffected;
    }

    private void RemoveAffected(BaseCharacter character)
    {
        affectedCharacters.Remove(character);
    }
}
