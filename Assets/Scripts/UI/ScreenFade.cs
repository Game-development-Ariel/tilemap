using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A black picture over the whole screen. It closes for a moment when the hero is caught (and hides his way back to the cell),
/// closes when a day ends, and opens again when the next tunnel is ready.
/// </summary>
public class ScreenFade : MonoBehaviour
{
    [SerializeField] private Image black;

    [Header("Events")]
    [SerializeField] private GameEvent playerCaught;
    [SerializeField] private GameEvent levelWon;
    [SerializeField] private GameEvent levelLost;
    [SerializeField] private GameEvent levelBuilt;

    [Tooltip("Seconds the screen takes to close or to open")]
    [SerializeField] private float fadeSeconds = 0.5f;

    [Tooltip("Seconds the screen stays black after the hero is caught")]
    [SerializeField] private float blackSecondsWhenCaught = 0.6f;

    [Tooltip("Seconds after the end of a day before the screen closes, so the last moment is seen")]
    [SerializeField] private float secondsBeforeEndFade = 1.5f;

    private bool dayIsOver;

    private void OnEnable()
    {
        playerCaught.Subscribe(Blink);
        levelWon.Subscribe(CloseForTheNight);
        levelLost.Subscribe(CloseForTheNight);
        levelBuilt.Subscribe(Open);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(Blink);
        levelWon.Unsubscribe(CloseForTheNight);
        levelLost.Unsubscribe(CloseForTheNight);
        levelBuilt.Unsubscribe(Open);
    }

    private void Blink()
    {
        if (!dayIsOver)
        {
            Restart(BlinkSlowly());
        }
    }

    private void CloseForTheNight()
    {
        dayIsOver = true;
        Restart(CloseSlowly());
    }

    private void Open()
    {
        dayIsOver = false;
        Restart(FadeTo(0f));
    }

    private void Restart(IEnumerator fade)
    {
        StopAllCoroutines();
        StartCoroutine(fade);
    }

    private IEnumerator BlinkSlowly()
    {
        yield return FadeTo(1f);
        yield return new WaitForSeconds(blackSecondsWhenCaught);
        yield return FadeTo(0f);
    }

    private IEnumerator CloseSlowly()
    {
        yield return new WaitForSeconds(secondsBeforeEndFade);
        yield return FadeTo(1f);
    }

    private IEnumerator FadeTo(float alpha)
    {
        Color color = black.color;
        while (!Mathf.Approximately(color.a, alpha))
        {
            color.a = Mathf.MoveTowards(color.a, alpha, Time.deltaTime / fadeSeconds);
            black.color = color;
            yield return null;
        }
    }
}
