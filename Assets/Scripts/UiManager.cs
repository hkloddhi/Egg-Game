using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI eggsText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI levelText;

    [Header("Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject settingsPanel;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

  private void Start()
{
   
    HideLevelComplete();
    CloseSettings();
}

    //=========================
    // UI TEXT
    //=========================

    public void UpdateEggs(int currentEggs, int targetEggs)
    {
        if (eggsText != null)
            eggsText.text = $"Eggs : {currentEggs} / {targetEggs}";
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = $"Coins : {score}";
    }

    public void UpdateLevel(int level)
    {
        if (levelText != null)
            levelText.text = $"Level : {level}";
    }

    //=========================
    // GAME OVER PANEL
    //=========================

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

  public void HideGameOver()
{
    if (gameOverPanel != null)
        gameOverPanel.SetActive(false);

    SceneManager.LoadScene(0);
}

    //=========================
    // LEVEL COMPLETE PANEL
    //=========================

    public void ShowLevelComplete()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
    }
    

    public void HideLevelComplete()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }

    //=========================
    // SETTINGS PANEL
    //=========================

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayButtonSound();
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayButtonSound();
    }
}