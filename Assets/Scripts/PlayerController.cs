using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;

    private Vector2 moveInput;
    private Rigidbody2D rb;
    private Animator animator;

    // Track facing direction (true = right, false = left)
    private bool isFacingRight = true;

    [Header("State")]
    [SerializeField]
    private bool _isMoving = false;
    public bool IsMoving
    {
        get => _isMoving;
        private set
        {
            _isMoving = value;
            if (animator != null)
                animator.SetBool("IsMoving", value);
        }
    }

    [SerializeField]
    private bool _isRunningPressed = false;
    public bool isRunningPressed
    {
        get => _isRunningPressed;
        set
        {
            _isRunningPressed = value;
            if (animator != null)
                animator.SetBool("IsRunningPressed", value);
        }
    }

    public float CurrentMoveSpeed
    {
        get
        {
            if (IsMoving)
            {
                return isRunningPressed ? runSpeed : walkSpeed;
            }
            else
            {
                return 0f;
            }
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * CurrentMoveSpeed, rb.linearVelocity.y);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        IsMoving = moveInput != Vector2.zero;

        // Check horizontal movement to flip direction
        if (moveInput.x > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (moveInput.x < 0 && isFacingRight)
        {
            Flip();
        }
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isRunningPressed = true;
        }
        else if (context.canceled)
        {
            isRunningPressed = false;
        }
    }

    private void Flip()
    {
        // Switch the direction flag
        isFacingRight = !isFacingRight;

        // Invert the local X scale
        Vector3 currentScale = transform.localScale;
        currentScale.x *= -1f;
        transform.localScale = currentScale;
    }
}