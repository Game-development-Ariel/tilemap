using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Moves the hero in the top-down tunnel. Holding the quiet key makes him walk slowly and without noise.
/// The movement goes through a Rigidbody2D, so the wall tiles stop him and he slides along them.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    // Angle 0 in Unity points right, but the hero's sprite is drawn facing up.
    private const float SpriteForwardOffsetDegrees = -90f;

    // Input weaker than this counts as "no input", so a small gamepad drift doesn't turn the body.
    // It is compared with the squared length of the input, so 0.01 means a tilt of 0.1.
    private const float MinInputToTurn = 0.01f;

    // Slower than this, in world units per second, the hero counts as standing (for example when he pushes against a wall).
    private const float MinSpeedToWalk = 0.1f;

    [Tooltip("Walking speed, in world units per second")]
    [SerializeField] private float walkSpeed = 3.6f;

    [Tooltip("Quiet walking is this part of the walking speed")]
    [Range(0.1f, 1f)]
    [SerializeField] private float quietSpeedPart = 0.5f;

    [Tooltip("How fast the body turns, in degrees per second")]
    [SerializeField] private float turnSpeed = 720f;

    [Tooltip("The child object that turns: the sprite")]
    [SerializeField] private Transform body;

    [Tooltip("The movement direction. Arrows, WASD and the left gamepad stick by default")]
    [SerializeField]
    private InputAction moveAction = new InputAction(type: InputActionType.Value, expectedControlType: nameof(Vector2));

    [Tooltip("Held to walk quietly. Shift by default")]
    [SerializeField] private InputAction quietAction = new InputAction(type: InputActionType.Button);

    private Rigidbody2D body2D;
    private Vector2 moveInput;

    /// <summary>True while the quiet key is held.</summary>
    public bool IsQuiet { get; private set; }

    /// <summary>True while the hero really moves across the floor. Walking into a wall doesn't count.</summary>
    public bool IsWalking => enabled && body2D.linearVelocity.magnitude > MinSpeedToWalk;

    private void Awake()
    {
        body2D = GetComponent<Rigidbody2D>();
        AddDefaultKeys();
    }

    // Unity runs this in the editor when the component is added or changed, so the keys show in the Inspector.
    private void OnValidate()
    {
        AddDefaultKeys();
    }

    /// <summary>Adds the default keys, so the actions work without setting them in the Inspector.</summary>
    private void AddDefaultKeys()
    {
        if (moveAction.bindings.Count == 0)
        {
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            moveAction.AddBinding("<Gamepad>/leftStick");
        }
        if (quietAction.bindings.Count == 0)
        {
            quietAction.AddBinding("<Keyboard>/leftShift");
            quietAction.AddBinding("<Keyboard>/rightShift");
            quietAction.AddBinding("<Gamepad>/buttonSouth");
        }
    }

    // An InputAction reads nothing until it is enabled.
    private void OnEnable()
    {
        moveAction.Enable();
        quietAction.Enable();
    }

    // While the movement is off the hero stands still, so nothing should think he still walks.
    private void OnDisable()
    {
        moveAction.Disable();
        quietAction.Disable();
        moveInput = Vector2.zero;
        body2D.linearVelocity = Vector2.zero;
    }

    private void Update()
    {
        moveInput = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
        IsQuiet = quietAction.IsPressed();
        TurnBodyTowardMovement();
    }

    // Physics runs in FixedUpdate, so the velocity is set here.
    private void FixedUpdate()
    {
        float speed = IsQuiet ? walkSpeed * quietSpeedPart : walkSpeed;
        body2D.linearVelocity = moveInput * speed;
    }

    /// <summary>Turns the body a little each frame toward the walking direction.</summary>
    private void TurnBodyTowardMovement()
    {
        if (body == null || moveInput.sqrMagnitude <= MinInputToTurn)
        {
            return; // When the hero stops, the body keeps facing the last direction.
        }

        // Atan2 gives the angle of the direction vector, in radians.
        float angle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg + SpriteForwardOffsetDegrees;
        Quaternion facing = Quaternion.Euler(0f, 0f, angle);

        // RotateTowards never passes the goal, so the turn is smooth and stops exactly on it.
        body.rotation = Quaternion.RotateTowards(body.rotation, facing, turnSpeed * Time.deltaTime);
    }
}
