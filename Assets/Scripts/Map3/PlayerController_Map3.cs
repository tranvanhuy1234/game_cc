using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController_Map3 : MonoBehaviour
{
    [Header("References")]
    public Transform body;
    public Animator anima;
    public Rigidbody2D rigidbody2d;

    [Header("Settings")]
    public float speed = 5f;

    // public để file khác (PlayerAudio_Map3) đọc được, 
    // [HideInInspector] để Editor không ghi đè code
    [HideInInspector]
    public InputAction MoveAction;

    private Vector2 lastMoveDirection = Vector2.down;

    void Awake()
    {
        // Khởi tạo InputAction trực tiếp trong Code cho cả Mũi tên và WASD
        MoveAction = new InputAction("Move", type: InputActionType.Value);

        MoveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/s")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/a")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/d")
            .With("Right", "<Keyboard>/rightArrow");
    }

    void OnEnable() => MoveAction.Enable();
    void OnDisable() => MoveAction.Disable();

    void Start()
    {
        if (rigidbody2d == null) rigidbody2d = GetComponent<Rigidbody2D>();
        if (body == null) body = transform.Find("Body");
        if (anima == null && body != null) anima = body.GetComponent<Animator>();
    }

    void Update()
    {
        Vector2 move = MoveAction.ReadValue<Vector2>();

        rigidbody2d.linearVelocity = move * speed;

        bool isMoving = move.sqrMagnitude > 0.01f;
        anima.SetBool("isMoving", isMoving);

        if (isMoving)
        {
            if (Mathf.Abs(move.y) > 0.1f)
            {
                lastMoveDirection = new Vector2(0, move.y > 0 ? 1 : -1);
            }
            else if (Mathf.Abs(move.x) > 0.1f)
            {
                lastMoveDirection = new Vector2(move.x > 0 ? 1 : -1, 0);
            }
        }

        anima.SetFloat("moveX", lastMoveDirection.x);
        anima.SetFloat("moveY", lastMoveDirection.y);
    }
}