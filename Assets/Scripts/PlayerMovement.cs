using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 3.0f;
    [SerializeField] float jumpForce = 5.0f;

    [SerializeField] Transform groundCheck;
    [SerializeField] float groundDistance = 0.3f;
    [SerializeField] LayerMask groundMask;

    InputSystem_Actions _inputActions;
    Rigidbody _rb;
    bool _isGrounded;

    void Awake()
    {
        _inputActions = new InputSystem_Actions();
    }

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        _inputActions.Player.Enable();
        _inputActions.Player.Jump.performed += ctx => Jump(ctx);
    }

    void OnDisable()
    {
        _inputActions.Player.Disable();
        _inputActions.Player.Jump.performed -= ctx => Jump(ctx);
    }

    void OnDestroy()
    {
        _inputActions.Dispose();
    }

    void Update()
    {
        Move();
    }

    void Move()
    {
        Vector2 moveInput = _inputActions.Player.Move.ReadValue<Vector2>();
        float horizontal = moveInput.x;
        float vertical = moveInput.y;

        Vector3 moveDirection = transform.right * horizontal + transform.forward * vertical;
        Vector3 move = moveDirection * (moveSpeed * Time.deltaTime);
        transform.position += move;
    }

    void Jump(CallbackContext context)
    {
        _isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (context.performed && _isGrounded)
        {
            _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, jumpForce, _rb.linearVelocity.z);
        }
    }
}
