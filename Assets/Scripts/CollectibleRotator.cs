using UnityEngine;

public class CollectibleRotator : MonoBehaviour
{
    public float rotationSpeed = 90f; // degrees per second

    void Start()
    {
        // Ensure X-axis is rotated 90 degrees at start
        Vector3 startRotation = transform.eulerAngles;
        startRotation.x = 270f;
        transform.eulerAngles = startRotation;
    }

    void Update()
    {
        // Rotate around global Y axis (visual spin)
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
    }
}
