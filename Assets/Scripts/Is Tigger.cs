using UnityEngine;

public class EggTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Eggs"))
        {
            ScoreManager.Instance.AddEggs(1);
         
            Destroy(other.gameObject);
        }

        if (other.CompareTag("coin"))
        {
            ScoreManager.Instance.AddCoins(1);
            SoundManager.Instance.PlayCoin();
            Destroy(other.gameObject);
        }
    }
}