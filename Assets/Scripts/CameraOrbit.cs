using UnityEngine;
using UnityEngine.InputSystem;

public class CameraOrbit : MonoBehaviour
{
    public Transform target;            // drag Saul_Remake_unity here
    public float distance = 4f;
    public float height = 1.5f;         // how high above his feet the camera looks
    public float sensitivity = 0.15f;
    public float minPitch = -20f;
    public float maxPitch = 70f;

    float yaw;
    float pitch = 15f;

    void Start() => yaw = transform.eulerAngles.y;

    void LateUpdate()
    {
        var mouse = Mouse.current;
        if (target == null || mouse == null) return;

        if (mouse.rightButton.isPressed)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Vector2 delta = mouse.delta.ReadValue();
            yaw += delta.x * sensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * sensitivity, minPitch, maxPitch);
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        distance = Mathf.Clamp(distance - mouse.scroll.ReadValue().y * 0.005f, 1.5f, 10f);

        Vector3 focus = target.position + Vector3.up * height;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = focus - rotation * Vector3.forward * distance;
        transform.rotation = rotation;
    }
}