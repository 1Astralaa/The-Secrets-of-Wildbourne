using UnityEngine;

public class Crouch : MonoBehaviour
{
    public float crouchHeight = 1f;
    public float standingHeight = 2f;

    private CapsuleCollider capsuleCollider;

    private void Start()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            capsuleCollider.height = crouchHeight;
        }
        else
        {
            capsuleCollider.height = standingHeight;
        }
    }
}
