using UnityEngine;

public class Rotation : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Degrees per second to rotate on the Y-axis")]
    public float rotationSpeed = 50f;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }
}