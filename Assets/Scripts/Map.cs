using System.Collections.Generic;
using UnityEngine;

public class Map : MonoBehaviour
{
    [SerializeField] private GameObject _tile;

    public int width = 10;
    public int height = 10;

    public Tile[,] grid;

    private Dictionary<Tile,Tile[]> neighborDictionary;

    public Tile[] Neighbors(Tile t)
    {
        return neighborDictionary[t];
    }
    
    public void Awake()
    {
        grid = new Tile[width, height];
        neighborDictionary = new Dictionary<Tile, Tile[]>();
        GenerateMap();
    }

    void GenerateMap()
    {
        for(int y = 0; y < height; y++)
        {
            for(int x = 0; x < width; x++)
            {
                grid[x,y] = Instantiate(_tile, new Vector3(x,0,y), Quaternion.identity).GetComponent<Tile>();
                grid[x,y].Init(x,y);
                float r = Random.Range(0.0f, 1.0f);
                if (r < 0.2f)
                {
                    grid[x,y].type = Tile.TileType.wall;
                }
                else if (r > 0.21f && r < 0.4f)
                    grid[x,y].type = Tile.TileType.woods;
                else
                    grid[x,y].type = Tile.TileType.plane;
            }
        }

        for(int y = 0; y < height; y++)
        {
            for(int x = 0; x < width; x++)
            {
                List<Tile> neighbors = new List<Tile>();
                if(y < height - 1)
                {
                    neighbors.Add(grid[x, y + 1]);
                }
                if(x < width - 1)
                {
                    neighbors.Add(grid[x + 1, y]);
                }
                if(y > 0)
                {
                    neighbors.Add(grid[x, y - 1]);
                }
                if(x > 0)
                {
                    neighbors.Add(grid[x - 1, y]);
                }
                neighborDictionary.Add(grid[x,y],neighbors.ToArray());
            }
        }
    }
}
