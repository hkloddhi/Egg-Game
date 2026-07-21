using UnityEngine;
using System.Collections;

public class Coin : MonoBehaviour
{
    public float rotateSpeed = 150f;
    public float moveUpDistance = 0.5f;
    public float collectTime = 0.2f;
    public ParticleSystem collectEffect;

    private bool collected = false;

    void Update()
    {
        if (!collected)
        {
            transform.Rotate (0, 0,rotateSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !collected)
        {
            StartCoroutine(CollectCoin());
        }
    }

    IEnumerator CollectCoin()
    {
        collected = true;

        GetComponent<Collider>().enabled = false;

        if (collectEffect != null)
            Instantiate(collectEffect, transform.position, Quaternion.identity);

        // 🔊 Sound Manager se sound play karo
        SoundManager.Instance.PlayCoin();

        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + Vector3.up * moveUpDistance;

        float t = 0;

        while (t < collectTime)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, endPos, t / collectTime);
            yield return null;
        }

        Destroy(gameObject);
    }
}