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

    Queue<Tile> dijkstra(Tile start, Tile end)
    {
        Dictionary<Tile, Tile> nextTile = new Dictionary<Tile, Tile>();
        Dictionary<Tile, int> costToReach = new Dictionary<Tile, int>();

        PriorityQueue<Tile> front = new PriorityQueue<Tile>();
        front.Enqueue(end, 0);
        costToReach[end] = 0;

        while (front.Count > 0)
        {
            Tile temp = front.Dequeue();
            if (temp == start)
                break;
            foreach (Tile n in _map.Neighbors(temp))
            {
                int newCost = costToReach[temp]+n._cost;
                if (costToReach.ContainsKey(n) == false || newCost < costToReach[n])
                {
                    if (n.type != Tile.TileType.wall)
                    {
                        costToReach[n] = newCost;
                        int priority = newCost;
                        front.Enqueue(n, priority);
                        nextTile[n] = temp;
                        n.cost = costToReach[n].ToString();
                    }
                }
            }
        }

        if (nextTile.ContainsKey(start) == false)
            return null;
        Queue<Tile>path = new Queue<Tile>();
        Tile currentTile = start;
        while(end != currentTile)
        {
            currentTile = nextTile[currentTile];
            path.Enqueue(currentTile);
        }

        return path;
    }

    public enum Algorithm
    {
        FloodFill = 1,
        dijkstra = 2,
        Astar = 3,
        newAstar = 4,
        none = 0
    }

    public Algorithm currentAlgorithm;

    public Queue<Tile> FindPath(Tile start, Tile end)
    {
        switch(currentAlgorithm)
        {
            case Algorithm.FloodFill:
                return FloodFill(start, end);
            case Algorithm.dijkstra:
                return dijkstra(start, end);
            case Algorithm.Astar:
                return Astar(start, end);
            case Algorithm.newAstar:
                return NewAstar(start, end);
            case Algorithm.none:
                print("None Selected");
                return null;
        }
        return null;
    }

    Queue<Tile> Astar(Tile start, Tile end)
    {
        Dictionary<Tile, Tile> nextTile = new Dictionary<Tile, Tile>();
        Dictionary<Tile, int> CostToReach = new Dictionary<Tile, int>();

        PriorityQueue<Tile> front = new PriorityQueue<Tile>();
        front.Enqueue(end, 0);
        CostToReach[end] = 0;

        while(front.Count > 0)
        {
            Tile temp = front.Dequeue();
            if(temp == start) break;

            foreach(Tile t in _map.Neighbors(temp))
            {
                int newCost = CostToReach[temp] + t._cost;
                if(CostToReach.ContainsKey(t) == false || newCost < CostToReach[t])
                {
                    if(t.type != Tile.TileType.wall)
                    {
                        CostToReach[t] = newCost;
                        int priority = newCost + Distance(t, start);
                        front.Enqueue(t, priority);
                        nextTile[t] = temp;
                        t.cost = CostToReach[t].ToString();
                    }
                }
            }
        }

        if(nextTile.ContainsKey(start) == false) return null;

        Queue<Tile> path = new Queue<Tile>();
        Tile pathTile = start;
        while(end != pathTile)
        {
            pathTile = nextTile[pathTile];
            path.Enqueue(pathTile);
        }
        return path;
    }

    int Distance(Tile t1, Tile t2)
    {
        return Mathf.Abs(t1._x - t2._x) + Mathf.Abs(t1._y - t2._y);
    }

    Queue<Tile> NewAstar(Tile start, Tile end)
    {
        Dictionary<Tile, Tile> nextTileToGoal = new Dictionary<Tile, Tile>();
        List<Tile> openList = new List<Tile>();
        HashSet<Tile> closeList = new HashSet<Tile>();

        openList.Add(end);

        while(openList.Count > 0)
        {
            Tile temp = openList[0];
            if(temp == start) break;
            for(int i = 1; i < openList.Count; i++)
            {
                if(openList[i].fCost < temp.fCost || openList[i].fCost == temp.fCost)
                {
                    if(openList[i].hCost < temp.hCost)
                    {
                        temp = openList[i];
                    }
                }
            }
            openList.Remove(temp);
            closeList.Add(temp);
            
            foreach(Tile t in _map.Neighbors(temp))
            {
                if(t.type == Tile.TileType.wall || closeList.Contains(t)) continue;
                int newcost = temp.gCost + newDistance(temp, t);
                if(newcost < t.gCost || !openList.Contains(t))
                {
                    t.gCost = newcost;
                    t.gCostText.text = t.gCost.ToString();
                    t.hCost = newDistance(temp, t);
                    t.hCostText.text = t.hCost.ToString();
                    t.cost = t.fCost.ToString();
                    nextTileToGoal[t] = temp;
                    if(!openList.Contains(t)) openList.Add(t);
                }
            }
        }
        if(nextTileToGoal.ContainsKey(start) == false) return null;
        Queue<Tile> path = new Queue<Tile>();
        Tile pathTile = start;
        while(end != pathTile)
        {
            pathTile = nextTileToGoal[pathTile];
            pathTile.cost = pathTile.fCost.ToString();
            path.Enqueue(pathTile);
        }
        return path;
    }

    int newDistance(Tile t1, Tile t2)
    {
        int distX = Mathf.Abs(t1._x - t2._x);
        int distY = Mathf.Abs(t1._y - t2._y);

        if(distX > distY) return 14*distY+10*(distX-distY);
        return 14*distX+10*(distY-distX);
    }
}
