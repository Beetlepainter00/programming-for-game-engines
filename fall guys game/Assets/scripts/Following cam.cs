using UnityEngine;

public class Followingcam : MonoBehaviour
{
    public Transform target;
    public float distance = 5.0f;
    public float heightOffset = 1.5f; // Aims at upper body/head instead of feet

    public float mouseSensitivity = 150f;
    public float minVerticalAngle = -20f;
    public float maxVerticalAngle = 70f;

    private float currentX = 0f;
    private float currentY = 15f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // LateUpdate prevents camera jitter by running after player movement finishes
    void LateUpdate()
    {
        if (target == null) return;

        // Read mouse input
        currentX += Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        currentY -= Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        currentY = Mathf.Clamp(currentY, minVerticalAngle, maxVerticalAngle);

        // Calculate rotation and position around the target
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 targetCenter = target.position + Vector3.up * heightOffset;
        Vector3 position = targetCenter - (rotation * Vector3.forward * distance);

        transform.position = position;
        transform.LookAt(targetCenter);
    }
}
