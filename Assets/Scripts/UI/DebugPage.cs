using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// A page for the team and for the presentation (F3). It shows what the hidden systems do right now:
/// the seed of the random tunnel, and the state of every guard's state machine.
/// While it is open, the guards' paths are drawn too (see PathLine).
/// </summary>
public class DebugPage : MonoBehaviour
{
    [SerializeField] private TunnelLevel level;
    [SerializeField] private Text text;

    [Tooltip("The object that is shown and hidden: the panel with the text")]
    [SerializeField] private GameObject page;

    [SerializeField] private InputAction toggleAction = new InputAction(type: InputActionType.Button);

    private readonly StringBuilder lines = new StringBuilder();

    private void Awake()
    {
        if (toggleAction.bindings.Count == 0)
        {
            toggleAction.AddBinding("<Keyboard>/f3");
        }
        DebugView.IsOn = false;
        page.SetActive(false);
    }

    private void OnEnable()
    {
        toggleAction.Enable();
    }

    private void OnDisable()
    {
        toggleAction.Disable();
    }

    private void Update()
    {
        if (toggleAction.WasPressedThisFrame())
        {
            DebugView.IsOn = !DebugView.IsOn;
            page.SetActive(DebugView.IsOn);
        }
        if (DebugView.IsOn && level.Map != null)
        {
            Write();
        }
    }

    private void Write()
    {
        lines.Clear();
        lines.AppendLine("random tunnel, seed " + level.Seed);
        lines.AppendLine("map " + level.Map.Width + " x " + level.Map.Height + ", " + level.Map.Rooms.Count + " rooms");
        // The page is open only for a short look, so searching the scene every frame is fine here.
        foreach (GuardBrain guard in FindObjectsByType<GuardBrain>(FindObjectsSortMode.None))
        {
            lines.AppendLine("guard: " + guard.State);
        }
        lines.Append("the line is the guard's path (BFS)");
        text.text = lines.ToString();
    }
}
