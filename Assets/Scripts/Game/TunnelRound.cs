using System.Collections;
using UnityEngine;

/// <summary>
/// The rules of a day in the tunnel:
/// being caught costs hope; bringing the water to the mattress wins the day; a day with no hope left is lost.
/// After a day ends, a new random tunnel is built for the next day.
/// </summary>
public class TunnelRound : MonoBehaviour
{
    [SerializeField] private TunnelLevel level;
    [SerializeField] private Hope hope;

    [Header("Events it listens to")]
    [SerializeField] private GameEvent playerCaught;
    [SerializeField] private GameEvent bottleDelivered;

    [Header("Events it raises")]
    [SerializeField] private GameEvent levelWon;
    [SerializeField] private GameEvent levelLost;

    [Tooltip("How much hope is lost every time the hero is caught")]
    [SerializeField] private int hopeLostWhenCaught = 10;

    [Tooltip("How much hope the water gives")]
    [SerializeField] private int hopeFromWater = 15;

    [Tooltip("Seconds between the end of a day and the next tunnel. The end text is read in this time")]
    [SerializeField] private float secondsUntilNextDay = 4f;

    [Tooltip("The number of the first day. In the story the hero starts to walk the corridors on day 23")]
    [SerializeField] private int firstDay = 23;

    /// <summary>The day that is played now. It goes up by one after every day, won or lost.</summary>
    public int Day { get; private set; }

    private bool dayIsOver;

    private void Awake()
    {
        Day = firstDay;
    }

    private void OnEnable()
    {
        playerCaught.Subscribe(OnCaught);
        bottleDelivered.Subscribe(OnDelivered);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(OnCaught);
        bottleDelivered.Unsubscribe(OnDelivered);
    }

    private void OnCaught()
    {
        if (dayIsOver)
        {
            return;
        }
        hope.Lose(hopeLostWhenCaught);
        if (hope.IsEmpty)
        {
            levelLost.Raise();
            StartCoroutine(StartNextDay(lostTheDay: true));
        }
    }

    private void OnDelivered()
    {
        if (dayIsOver)
        {
            return;
        }
        hope.Add(hopeFromWater);
        levelWon.Raise();
        StartCoroutine(StartNextDay(lostTheDay: false));
    }

    private IEnumerator StartNextDay(bool lostTheDay)
    {
        dayIsOver = true;
        yield return new WaitForSeconds(secondsUntilNextDay);
        if (lostTheDay)
        {
            hope.ResetToStart(); // A night of sleep gives back a little hope.
        }
        Day++;
        dayIsOver = false;
        level.BuildNewLevel();
    }
}
