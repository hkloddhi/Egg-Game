using UnityEngine;

public class RotateCube : MonoBehaviour
{
    public float rotationSpeed = 0.01f;

    void Update()
    {
        transform.Rotate( rotationSpeed * Time.deltaTime, 0f,0f);
            
    }
}