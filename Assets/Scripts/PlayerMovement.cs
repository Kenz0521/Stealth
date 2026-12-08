using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sneakSpeed = 2f;
    [SerializeField] private float turnSpeed = 10f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private PlayerInput playerInput;
    private InputAction sneakAction;

    public bool IsSneaking { get; private set; }

    // Used by the guard's hearing sensor.
    public bool IsMoving
    {
        get { return moveInput.sqrMagnitude > 0.01f; }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        playerInput = GetComponent<PlayerInput>();
        sneakAction = playerInput.actions.FindAction("Sneak");
    }

    // Receives movement input.
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    // Sneak while Left Shift is held.


    void FixedUpdate()
    {
        IsSneaking = sneakAction.IsPressed();

        MovePlayer();
    }

    void MovePlayer()
    {
        // Choose movement speed.
        float currentSpeed = IsSneaking
            ? sneakSpeed : moveSpeed;

        Vector3 movement = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        movement = Vector3.ClampMagnitude(movement, 1f);

        // Preserve vertical velocity for gravity.
        rb.linearVelocity = new Vector3(
            movement.x * currentSpeed,
            rb.linearVelocity.y,
            movement.z * currentSpeed
        );

        // Face the movement direction.
        if (movement.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(movement);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    turnSpeed * Time.fixedDeltaTime
                )
            );
        }
    }
}
