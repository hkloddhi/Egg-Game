using UnityEngine;

public class SnakeFollow : MonoBehaviour
{
    public Transform player;

    [Header("Movement")]
    public float baseMoveSpeed = 2f;
    public float speedIncreasePerLevel = 0.5f;
    public float rotateSpeed = 10f;

    private float moveSpeed;

    private void Start()
    {
        UpdateSpeed();
    }

    public void UpdateSpeed()
    {
        if (LevelManager.Instance != null)
        {
            moveSpeed = baseMoveSpeed +
                        ((LevelManager.Instance.CurrentLevel - 1) * speedIncreasePerLevel);
        }
        else
        {
            moveSpeed = baseMoveSpeed;
        }

        Debug.Log("Enemy Speed = " + moveSpeed);
    }

    private void Update()
    {
        if (player == null) return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotateSpeed * Time.deltaTime);
        }

        transform.position += transform.forward * moveSpeed * Time.deltaTime;
    }
}