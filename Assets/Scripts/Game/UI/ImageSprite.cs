using UnityEngine;
using UnityEngine.UI;

public class ImageSprite : MonoBehaviour
{
    private Image image;

    [SerializeField] private Sprite plantSprite;
    [SerializeField] private Sprite zombieSprite;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    private void Start()
    {
        if (LevelManager.Instance != null)
        {
            if (LevelManager.Instance.levelConfig.zombieFaction)
            {
                image.sprite = zombieSprite;
            }
            else
            {
                image.sprite = plantSprite;
            }
        }
    }
}
