using Priority_Queue;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Dijkstra : MonoBehaviour
{
    public GridGenerator GridData;
    
    // A priority queue containing shortest distances so we know which one to take next
    SimplePriorityQueue<Vector3, int> priorityQueue;

    HashSet<Vector3> visited;

    // Keep track of visited nodes + which nodes did we get from
    // Necessary later for building the path
    Dictionary<Vector3, Vector3> cellParents;
    
    void Start()
    {
        priorityQueue = new SimplePriorityQueue<Vector3, int>();
        visited = new HashSet<Vector3>();
        cellParents = new Dictionary<Vector3, Vector3>();
    }

    public void TimedSearchExecution()
    {
        ExecutionTimer.TimeExecution(Search, "Dijkstra");
    }

    public void Search()
    {
        ClearLists();
        GridData.ClearPath();

        // A list of all nodes that are walkable, initialized to have infinity distance from start
        Dictionary<Vector3, int> distances = GridData.WalkableCells.ToDictionary(x => x, x => int.MaxValue);

        // The distance from the start to itself is 0
        distances[GridData.StartPosition] = 0;

        priorityQueue.Enqueue(GridData.StartPosition, 0);
        visited.Add(GridData.StartPosition);

        while (priorityQueue.Count > 0)
        {
            var currentCell = priorityQueue.Dequeue();

            if (currentCell == GridData.EndPosition)
            {
                // If the goal position is the lowest position in the priority queue then there are
                // no other nodes that could possibly have a shorter path.
                Debug.Log("Dijkstra: Destination reached! Nodes searched: " + visited.Count);
                GridData.VisualizePath(cellParents);
                return;
            }

            var neighbours = GridData.GetNeighbours(currentCell);
            foreach (Vector3 neighbour in neighbours)
            {
                if (!visited.Contains(neighbour))
                {
                    int dist = distances[currentCell] + 1;

                    // If the distance to the parent, PLUS the distance added by the neighbor,
                    // is less than the current distance to the neighbor,
                    // update the neighbor's parent to curr as well as its shortest distance
                    if (dist < distances[neighbour])
                    {
                        distances[neighbour] = dist;

                        priorityQueue.Enqueue(neighbour, dist);
                        visited.Add(neighbour);
                        cellParents[neighbour] = currentCell;
                    }
                }
            }
        }
        Debug.Log("Dijkstra: Could not reach the destination. Nodes searched: " + visited.Count);
    }

    private void ClearLists()
    {
        priorityQueue.Clear();
        visited.Clear();
        cellParents.Clear();
    }
}
