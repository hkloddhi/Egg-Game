using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int Eggs { get; private set; }
    public int Coins { get; private set; }

    private int eggObjective = 36;

    private const string ScoreKey = "PlayerScore";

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

        Coins = PlayerPrefs.GetInt(ScoreKey, 0);
    }

    private void Start()
    {
        RefreshUI();
    }

    public void AddEggs(int amount)
    {
        Eggs += amount;

        if (Eggs >= eggObjective)
        {
            Eggs = eggObjective;
            RefreshUI();

            if (LevelManager.Instance != null)
                LevelManager.Instance.CompleteCurrentLevel();

            return;
        }

        RefreshUI();
    }

    public void AddCoins(int amount)
    {
        Coins += amount;

        PlayerPrefs.SetInt(ScoreKey, Coins);
        PlayerPrefs.Save();

        RefreshUI();
    }

    public void ResetScoreAndEggs()
    {
        Eggs = 0;
        
        PlayerPrefs.Save();

        RefreshUI();
    }

    public void SetEggObjective(int objective)
    {
        eggObjective = objective;
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (UiManager.Instance == null)
            return;

        UiManager.Instance.UpdateEggs(Eggs, eggObjective);
        UiManager.Instance.UpdateScore(Coins);

        if (LevelManager.Instance != null)
            UiManager.Instance.UpdateLevel(LevelManager.Instance.CurrentLevel);
    }
}