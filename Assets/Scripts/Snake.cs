using UnityEngine;

public class Snake : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(other.gameObject);

            if (UiManager.Instance != null)
            {
                UiManager.Instance.ShowGameOver();
            }

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayGameOver();
            }
        }
    }
}