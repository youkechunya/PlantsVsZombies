using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    private BaseCharacter character;

    private Slider healthSlider;
    private Image healthImage;
    [SerializeField] private Gradient gradient = new();

    public Image border;

    private GameObject bar;
    private Canvas barCanvas;

    private void Awake()
    {
        bar = transform.GetChild(0).gameObject;
        barCanvas = transform.GetComponent<Canvas>();
        character = GetComponentInParent<BaseCharacter>();
        healthSlider = GetComponent<Slider>();
        healthSlider.interactable = false;
        healthImage = bar.transform.Find("Health").GetComponent<Image>();
        gradient.mode = GradientMode.Fixed;
        gradient.colorKeys = new GradientColorKey[]
        {
            new(Color.red,0.25f),
            new(Color.yellow,0.6f),
            new(Color.green,1)
        };
        character.OnHealthBarUpdate += OnHealthChanged;
        border = bar.transform.Find("Border").GetComponent<Image>();
        bar.SetActive(GlobalManager.Instance.showHealthBar);
    }

    private void Update()
    {
        if (border == null)
            border = transform.Find("Border").GetComponent<Image>();
        border.color = character.IgnoreNextDamage ? Color.yellow : Color.black;
        if (character != null)
            barCanvas.sortingOrder = character.sortingGroup.sortingOrder + 1;
        bar.SetActive(GlobalManager.Instance.showHealthBar);
    }

    private void OnDestroy()
    {
        character.OnHealthBarUpdate -= OnHealthChanged;
    }

    private void OnHealthChanged()
    {
        if (character.Health <= 0)
        {
            UpdateHealthBar(0);
        }

        if (character.maxHealth.GetValue() == 0)
            return;

        if (character is BaseZombie zombie)
        {
            if (zombie.hasArmor)
            {
                if (((float)character.maxHealth.GetValue() + zombie.armor.GetMaxHealth()) == 0)
                    return;
                UpdateHealthBar(((float)character.Health + zombie.armor.GetCurrentHealth()) / ((float)character.maxHealth.GetValue() + zombie.armor.GetMaxHealth()));
            }
            else
            {
                UpdateHealthBar((float)character.Health / (float)character.maxHealth.GetValue());
            }
        }
        else
        {
            UpdateHealthBar((float)character.Health / (float)character.maxHealth.GetValue());
        }
    }

    private void UpdateHealthBar(float value)
    {
        healthSlider.value = value;
        healthImage.color = gradient.Evaluate(healthSlider.normalizedValue);
    }
}
