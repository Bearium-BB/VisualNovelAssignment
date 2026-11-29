using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SwitchPuzzle : MonoBehaviour
{
    public List<Switch> switches = new List<Switch>();

    // The correct positions of the switches to solve the puzzle
    public List<bool> switchPositions = new List<bool>();

    public UnityEvent onPuzzleSolved;

    public bool HasBeenSolved;

    // This method checks if the current state of the switches matches the correct positions
    void isSolved()
    {
        if (switches.Count != switchPositions.Count)
        {
            Debug.LogError("Switches and switch positions lists must be of the same length.");
            return;
        }

        if (HasBeenSolved) 
        {
            return;
        }

        // Check if the current state of the switches matches the correct positions
        for (int i = 0; i < switches.Count; i++)
        {
            if (switches[i].isOn != switchPositions[i])
            {
                return;
            }
        }

        Debug.Log("Puzzle Solved!");

        HasBeenSolved = true;
        onPuzzleSolved.Invoke();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        isSolved();
    }
}
