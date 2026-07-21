using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioSource sfxSource;

    public AudioClip buttonSound;
    public AudioClip gameOverSound;
    public AudioClip coinSound;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // Button Click Sound
    public void PlayButtonSound()
    {
        sfxSource.PlayOneShot(buttonSound);
    }

    // Game Over Sound
    public void PlayGameOver()
    {
        sfxSource.PlayOneShot(gameOverSound);
    }

    // Coin Collect Sound
    public void PlayCoin()
    {
        sfxSource.PlayOneShot(coinSound);
    }
}