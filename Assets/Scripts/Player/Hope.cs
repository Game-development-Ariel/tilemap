using System;
using UnityEngine;

/// <summary>
/// The hero's hope, from 0 to the maximum. It is the "life" of the game: being caught lowers it, and pages raise it.
/// This script only holds the number. The round rules decide what happens when it reaches 0.
/// </summary>
public class Hope : MonoBehaviour
{
    [SerializeField] private int maximum = 100;

    [Tooltip("The hope at the start of the first day, and after a day that ended with no hope")]
    [SerializeField] private int atStart = 50;

    public int Current { get; private set; }
    public int Maximum => maximum;
    public bool IsEmpty => Current <= 0;

    /// <summary>The hope as a part of the maximum, from 0 to 1.</summary>
    public float Part => (float)Current / maximum;

    /// <summary>Raised after every change, so the hope bar and the hero's light can follow.</summary>
    public event Action Changed;

    private void Awake()
    {
        Current = atStart;
    }

    public void Add(int amount)
    {
        Set(Current + amount);
    }

    public void Lose(int amount)
    {
        Set(Current - amount);
    }

    public void ResetToStart()
    {
        Set(atStart);
    }

    private void Set(int value)
    {
        Current = Mathf.Clamp(value, 0, maximum);
        Changed?.Invoke();
    }
}
