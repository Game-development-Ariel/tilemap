using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A key that builds a new random tunnel right away (R by default).
/// It is there to show the random generation: every press gives a different level.
/// </summary>
public class NewTunnelKey : MonoBehaviour
{
    [SerializeField] private TunnelLevel level;

    [SerializeField] private InputAction newTunnelAction = new InputAction(type: InputActionType.Button);

    private void Awake()
    {
        if (newTunnelAction.bindings.Count == 0)
        {
            newTunnelAction.AddBinding("<Keyboard>/r");
        }
    }

    private void OnEnable()
    {
        newTunnelAction.Enable();
    }

    private void OnDisable()
    {
        newTunnelAction.Disable();
    }

    private void Update()
    {
        if (newTunnelAction.WasPressedThisFrame())
        {
            level.BuildNewLevel();
        }
    }
}
