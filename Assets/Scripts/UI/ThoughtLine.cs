using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The line of text at the bottom of the screen: the hero's thoughts. It shows a text for a few seconds and fades out.
/// A new thought replaces the one that is showing.
/// </summary>
public class ThoughtLine : MonoBehaviour
{
    [SerializeField] private Text text;

    [Tooltip("Seconds the text takes to fade out at the end")]
    [SerializeField] private float fadeSeconds = 0.8f;

    private float secondsLeft;

    private void Awake()
    {
        SetAlpha(0f);
    }

    public void Show(string thought, float seconds)
    {
        text.text = thought;
        secondsLeft = seconds;
    }

    private void Update()
    {
        if (secondsLeft <= 0f)
        {
            return;
        }
        secondsLeft -= Time.deltaTime;
        // In the last fadeSeconds the alpha goes down from 1 to 0. Before that it is clamped to 1.
        SetAlpha(Mathf.Clamp01(secondsLeft / fadeSeconds));
    }

    private void SetAlpha(float alpha)
    {
        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }
}
