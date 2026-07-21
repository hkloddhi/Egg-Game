using UnityEngine;

[RequireComponent(typeof(LevelGenerator))]
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [SerializeField] private LevelGenerator levelGenerator;

    public int CurrentLevel { get; private set; }

    private const string LevelKey = "PlayerLevel";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (levelGenerator == null)
            levelGenerator = GetComponent<LevelGenerator>();

        // Load Saved Level
        CurrentLevel = PlayerPrefs.GetInt(LevelKey, 1);

        Debug.Log("Loaded Level : " + CurrentLevel);
    }

    private void Start()
    {
        StartNewLevel();
    }

    private void StartNewLevel()
    {
        // Generate Level
        if (levelGenerator != null)
        {
            levelGenerator.ClearLevel();
            levelGenerator.GenerateLevel(CurrentLevel);
        }

        // Update UI
        if (UiManager.Instance != null)
            UiManager.Instance.UpdateLevel(CurrentLevel);

        // Set Egg Target
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.SetEggObjective(36);

        // Update Enemy Speed
        SnakeFollow[] enemies = Object.FindObjectsByType<SnakeFollow>(FindObjectsSortMode.None);

        foreach (SnakeFollow enemy in enemies)
        {
            enemy.UpdateSpeed();
        }
    }

    public void CompleteCurrentLevel()
    {
        if (UiManager.Instance != null)
            UiManager.Instance.ShowLevelComplete();
    }

    public void NextLevel()
    {
        CurrentLevel++;

        PlayerPrefs.SetInt(LevelKey, CurrentLevel);
        PlayerPrefs.Save();

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResetScoreAndEggs();

        StartNewLevel();
        UiManager.Instance.HideLevelComplete();
    }

    public void RestartLevel()
    {
        if (UiManager.Instance != null)
        {
            UiManager.Instance.HideGameOver();
            UiManager.Instance.HideLevelComplete();
        }

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResetScoreAndEggs();

        StartNewLevel();
    }

    public void GameOver()
    {
        if (UiManager.Instance != null)
            UiManager.Instance.ShowGameOver();
    }
}