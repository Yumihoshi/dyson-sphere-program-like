using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 3.0f;

    InputSystem_Actions inputActions;
    Transform cameraTransform;

    void Awake()
    {
        inputActions = new InputSystem_Actions();
        cameraTransform = Camera.main != null ? Camera.main.transform : null;
        if (cameraTransform == null)
        {
            Debug.LogError("PlayerMovement: 找不到带 MainCamera 标签的摄像机", this);
        }
    }

    void OnEnable()
    {
        inputActions.Player.Enable();
    }

    void OnDisable()
    {
        inputActions.Player.Disable();
    }

    void OnDestroy()
    {
        inputActions.Dispose();
    }

    void Update()
    {
        if (cameraTransform == null)
        {
            return;
        }

        Vector2 move = inputActions.Player.Move.ReadValue<Vector2>();
        Vector3 input = new Vector3(move.x, 0f, move.y);
        Quaternion yawRotation = Quaternion.Euler(0f, cameraTransform.eulerAngles.y, 0f);
        Vector3 direction = yawRotation * input;
        direction = Vector3.ClampMagnitude(direction, 1f);

        transform.Translate(direction * (moveSpeed * Time.deltaTime), Space.World);
    }
}
