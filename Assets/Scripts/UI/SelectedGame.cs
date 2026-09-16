using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectedGame : MonoBehaviour
{
    public TMP_Text title;

    [SerializeField] private TMP_Dropdown adjutantDropdown;
    [SerializeField] private TMP_Dropdown factionDropdown;
    [SerializeField] private List<FactionConfig> factionConfigs;

    /// <summary>
    /// πÿø®≈‰÷√
    /// </summary>
    public LevelConfig levelConfig;

    public void StartGame()
    {
        LevelPackage levelPackage = new()
        {
            levelConfig = levelConfig,
            Adjutant = (AdjutantType)adjutantDropdown.value,
            factionConfig = factionConfigs[factionDropdown.value],
        };
        GlobalManager.Instance.currentLevelPackage = levelPackage;
        SceneManager.LoadSceneAsync(LoadingManager.GAME);
    }

    public void ReturnToMenu()
    {
        gameObject.SetActive(false);
    }
}

public class LevelPackage
{
    public LevelConfig levelConfig;
    private AdjutantType adjutant;
    public AdjutantType Adjutant
    {
        get { return adjutant; }
        set
        {
            adjutant = value;
            
            if (adjutant == AdjutantType.Eva)
            {
                adjutantColor = Color.blue;
            }
            else if (adjutant == AdjutantType.Sofia)
            {
                adjutantColor = Color.red;
            }
            else
            {
                adjutantColor = Color.white;
            }
        }
    }
    public Color adjutantColor;
    public FactionConfig factionConfig;
}
