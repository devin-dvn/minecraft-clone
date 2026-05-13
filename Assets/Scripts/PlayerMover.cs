using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpPower = 5f;
    public float gravity = -9.81f;

    public Transform cameraHolder;
    public float mouseSensitivity = 2f;

    private CharacterController controller;

    private Vector3 velocity;

    private float xRotation = 0f;

    public LayerMask groundMask;
    public float groundCheckDistance = 0.2f;
    private bool isGrounded;

    void CheckGround()
    {
        isGrounded = Physics.Raycast(
            transform.position,
            Vector3.down,
            groundCheckDistance,
            groundMask
        );
    }

    void OnDrawGizmos()
    {
        //Debug.Log("OnDrawGizmos Called");
        Gizmos.color = Color.red;

        Gizmos.DrawLine(
            transform.position,
            transform.position +
            Vector3.down * groundCheckDistance
        );

        //Gizmos.DrawSphere(transform.position, 1f);
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        CheckGround();
        Move();
        Look();
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move =
            transform.right * x +
            transform.forward * z;

        controller.Move(move * moveSpeed * Time.deltaTime);

        if (isGrounded)
        {
            velocity.y = -1f;

            if (Input.GetButtonDown("Jump"))
            {
                velocity.y = jumpPower;
            }
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);
    }

    void Look()
    {
        float mouseX =
            Input.GetAxis("Mouse X") *
            mouseSensitivity;

        float mouseY =
            Input.GetAxis("Mouse Y") *
            mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraHolder.localRotation =
            Quaternion.Euler(xRotation, 0f, 0f);
    }
}