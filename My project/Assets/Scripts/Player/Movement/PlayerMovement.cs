using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // These are the variables.
    public float moveSpeed = 4f;
    public float jumpForce = 5f;
    public LayerMask groundMask;

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        // This gets the Rigidbody from the player and prevents them from tripping over.
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        // This checks if jump button is pressed, if the player is on the ground and applies a force to them.
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void FixedUpdate()
    {
        if (Time.timeScale == 0f) return;

        // This gets horizontal and vertical inputs.
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // This calculates the movement direciton based on the player rotation, keeps y level velocity while changing X/Z movement and applies velocity to the Rigidbody.
        Vector3 move = (transform.forward * v + transform.right * h) * moveSpeed;
        Vector3 newVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);
        rb.linearVelocity = newVelocity;

        // This checks if the player is touching the ground using Raycasts.
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f, groundMask);
    }
}