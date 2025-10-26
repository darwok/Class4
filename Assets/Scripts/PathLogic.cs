using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class PathLogic : MonoBehaviour
{
    public PathFinding _pathFinding;
    public Map _map;

    public Tile _startTile;
    public Tile _endTile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Tile temp = GetTileUnder();
            if(temp != null && temp.type == Tile.TileType.wall)
            {
                print("This is a Wall");
                return;
            }
            if(temp != null)
            {
                _startTile = temp;

            }
        }
        if(Input.GetMouseButtonDown(1))
        {
            Tile temp = GetTileUnder();
            if(temp != null && temp.type == Tile.TileType.wall)
            {
                print("This is a Wall");
                return;
            }
            if(temp != null)
            {
                _endTile = temp;

            }
        }

        if(Input.GetKeyDown(KeyCode.Space))
        {
            CalculatePath(_startTile, _endTile);
        }
    }

    void CalculatePath(Tile start, Tile end)
    {
        Queue<Tile> path = _pathFinding.FindPath(start, end);
        if(path == null)
        {
            print("NO PATH");
        }
        else
        {
            foreach(Tile t in path)
            {
                t.selected = Color.red;
            }
        }
    }

    private Tile GetTileUnder()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        bool wasHit = Physics.Raycast(ray, out hit, math.INFINITY,LayerMask.GetMask("Tiles"));
        if(wasHit) return hit.transform.GetComponent<Tile>();
        else return null;
    }
}
