using System.Collections.Generic;
using UnityEngine;

public class Radiation : MonoBehaviour
{
    public float existTime = 10f;
    public float currentTime = 10f;

    [SerializeField] private float weakness = 1f;
    [SerializeField] private SpriteRenderer background;
    private Color color;

    private readonly HashSet<BaseCharacter> affectedCharacters = new();
    private readonly float checkRadius = 1.4f;
    private readonly float updateInterval = 0.2f;
    private float updateTimer = 0f;

    private void OnEnable()
    {
        weakness = 1f;
        currentTime = existTime;
        color = background.color;
        affectedCharacters.Clear();
        updateTimer = 0f;
    }

    private void Update()
    {
        if (currentTime > 0f)
        {
            currentTime -= Time.deltaTime;
            weakness = currentTime / existTime;
            transform.Rotate(new Vector3(0, 0, 500f * Time.deltaTime));

            if (background != null)
            {
                color.a = weakness;
                background.color = color;
            }

            updateTimer += Time.deltaTime;
            if (updateTimer >= updateInterval)
            {
                updateTimer = 0f;
                UpdateRadiationEffect();
            }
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
    }
}
