
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool movementLocked = false;
    private bool externalMovement = false;
    private Vector2 externalVelocity;

    public Vector2 MoveInput => moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (externalMovement)
        {
            rb.linearVelocity = externalVelocity;
        }
        else if (movementLocked)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        if (movementLocked || externalMovement)
            return;

        moveInput = context.ReadValue<Vector2>();
    }

    public void SetMovementLocked(bool locked)
    {
        movementLocked = locked;

        if (locked)
            moveInput = Vector2.zero;
    }

    public void SetExternalVelocity(Vector2 velocity)
    {
        externalMovement = true;
        externalVelocity = velocity;
    }

    public void StopExternalMovement()
    {
        externalMovement = false;
        externalVelocity = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
    }
}


