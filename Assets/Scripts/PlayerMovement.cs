using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float _moveSpeed = 3.0f;
    [SerializeField] float _jumpForce = 5.0f;

    [SerializeField] Transform _groundCheck;
    [SerializeField] float _groundDistance = 0.3f;
    [SerializeField] LayerMask _groundMask;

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
        _inputActions.Player.Jump.performed += Jump;
    }

    void OnDisable()
    {
        _inputActions.Player.Disable();
        _inputActions.Player.Jump.performed -= Jump;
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
        Vector3 move = moveDirection * (_moveSpeed * Time.deltaTime);
        transform.position += move;
    }

    void Jump(CallbackContext context)
    {
        _isGrounded = Physics.CheckSphere(_groundCheck.position, _groundDistance, _groundMask);
        if (context.performed && _isGrounded)
        {
            _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, _jumpForce, _rb.linearVelocity.z);
        }
    }
}
