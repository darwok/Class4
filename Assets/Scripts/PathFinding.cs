using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PathFinding : MonoBehaviour
{
    private Map _map;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _map = GetComponent<Map>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    Queue<Tile> FloodFill(Tile start, Tile end)
    {
        Dictionary<Tile, Tile> NextTile = new Dictionary<Tile, Tile>();
        Queue<Tile> front = new Queue<Tile>();
        List<Tile> visited = new List<Tile>();
        front.Enqueue(end);
        while(front.Count > 0)
        {
            Tile temp = front.Dequeue();
            foreach(Tile n in _map.Neighbors(temp))
            {
                if(visited.Contains(n) == false && front.Contains(n) == false)
                {
                    if(n.type != Tile.TileType.wall)
                    {
                        front.Enqueue(n);
                        NextTile[n] = temp;
                    }
                }
            }
            visited.Add(temp);
        }

        if(visited.Contains(start) == false)
        {
            return null;
        }

        Queue<Tile> path = new Queue<Tile>();
        Tile CurrentPath = start;
        while(CurrentPath != end)
        {
            CurrentPath = NextTile[CurrentPath];
            print(CurrentPath);
            path.Enqueue(CurrentPath);
        }

        return path;
    }

    public enum Algorithm
    {
        FloodFill = 1,
        none = 0
    }

    public Algorithm currentAlgorithm;

    public Queue<Tile> FindPath(Tile start, Tile end)
    {
        switch(currentAlgorithm)
        {
            case Algorithm.FloodFill:
                return FloodFill(start, end);
            case Algorithm.none:
                return null;
        }
        return null;
    }
}
