using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BFS : MonoBehaviour
{
    public GridGenerator GridData;

    Queue<Vector3> queue;
    HashSet<Vector3> visited;

    // Keep track of visited notes + which nodes did we get from
    // Necessary later for building the path
    Dictionary<Vector3, Vector3> cellParents;

    private void Start()
    {
        queue = new Queue<Vector3>();
        visited = new HashSet<Vector3>();
        cellParents = new Dictionary<Vector3, Vector3>();
    }

    public void TimedSearchExecution()
    {
        ExecutionTimer.TimeExecution(Search, "BFS");
    }

    public void Search()
    {
        ClearData();
        GridData.ClearPath();

        queue.Enqueue(GridData.StartPosition);
        visited.Add(GridData.StartPosition);

        while (queue.Count > 0)
        {
            var currentCell = queue.Dequeue();

            if(currentCell == GridData.EndPosition)
            {
                Debug.Log("BFS: Destination reached! Nodes searched: " + visited.Count);
                GridData.VisualizePath(cellParents);
                return;
            }

            var neighbours = GridData.GetNeighbours(currentCell);
            foreach (var neighbour in neighbours)
            {
                if(!visited.Contains(neighbour))
                {
                    queue.Enqueue(neighbour);
                    visited.Add(neighbour);
                    cellParents[neighbour] = currentCell;
                }
            }
        }

        Debug.Log("BFS: Could not reach the destination. Nodes searched: " + visited.Count);
    }

    private void ClearData()
    {
        queue.Clear();
        visited.Clear();
        cellParents.Clear();
    }
}
