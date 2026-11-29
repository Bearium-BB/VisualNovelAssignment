using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FuseManager : MonoBehaviour
{
    public GameObject panel;
    public List<FuseDropTarget> fuseDropTargets = new List<FuseDropTarget>();

    public UnityEvent onSolved;

    public bool hasBeenSolved;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        SolvedPuzzle();
    }

    public void SolvedPuzzle()
    {
        if(hasBeenSolved)
        {
            return;
        }

        foreach (FuseDropTarget fuseDropTarget in fuseDropTargets)
        {
            if (!fuseDropTarget.hasFuse)
            {
                return;
            }
        }

        hasBeenSolved = true;

        onSolved?.Invoke();  

        Debug.Log("Puzzle Solved!");

    }
    public void Open()
    {
        GameplayGameManager.instance.TryOpen(panel, true);
    }

    public void Close()
    {
        GameplayGameManager.instance.Close(panel);
    }
}
