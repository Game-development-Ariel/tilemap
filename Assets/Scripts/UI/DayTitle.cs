using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows "Day 23" in the middle of the screen for a moment, every time a new tunnel is built.</summary>
public class DayTitle : MonoBehaviour
{
    [SerializeField] private TunnelRound round;
    [SerializeField] private GameEvent levelBuilt;
    [SerializeField] private Text text;

    [Tooltip("The word before the number")]
    [SerializeField] private string dayWord = "Day";

    [SerializeField] private float secondsShown = 2.5f;
    [SerializeField] private float fadeSeconds = 1f;

    private float secondsLeft;

    private void OnEnable()
    {
        levelBuilt.Subscribe(Show);
    }

    private void OnDisable()
    {
        levelBuilt.Unsubscribe(Show);
    }

    private void Show()
    {
        text.text = dayWord + " " + round.Day;
        secondsLeft = secondsShown + fadeSeconds;
    }

    private void Update()
    {
        secondsLeft = Mathf.Max(0f, secondsLeft - Time.deltaTime);
        Color color = text.color;
        color.a = Mathf.Clamp01(secondsLeft / fadeSeconds);
        text.color = color;
    }
}
