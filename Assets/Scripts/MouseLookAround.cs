using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLookAround : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera Settings")]
    public float mouseSensitivity = 0.2f;
    public float distance = 5f;
    public float height = 2f;

    [Header("Vertical Rotation Limits")]
    public float minPitch = -30f;
    public float maxPitch = 80f;

    private float yaw = 0f;
    private float pitch = 20f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        // Read mouse movement using the New Input System
        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            yaw += mouseDelta.x * mouseSensitivity;
            pitch -= mouseDelta.y * mouseSensitivity;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        // Calculate camera rotation
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        // Position the camera behind the player
        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        transform.position = target.position + Vector3.up * height + offset;

        // Look at the player
        transform.LookAt(target.position + Vector3.up * height);
    }
}