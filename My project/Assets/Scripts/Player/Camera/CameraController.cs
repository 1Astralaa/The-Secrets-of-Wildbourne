using UnityEngine;

public class CameraController : MonoBehaviour
{
    // These are the variables.
    public float sensitivty = 2f;
    private float xRotation = 0f;

    void Start()
    {
        // This locks the mouse cursor to the centre of the screen.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // This gets the mouse input.
        float mouseX = Input.GetAxis("Mouse X") * sensitivty;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivty;

        // This adjust vertical rotation and makes it so the player can't flip the camera.
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // This applies the vertical rotation to the camera and rotates the player horizontally.
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.parent.Rotate(Vector3.up * mouseX);
    }
}