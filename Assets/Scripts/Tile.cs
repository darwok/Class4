using UnityEngine;

public class Tile : MonoBehaviour
{

    public enum TileType
    {
	    plane,
	    wall
    }

    private int x;
    private int y;

    private Color c;
    private TileType tiletype;

    public void Init(int x, int y)
    {
        this.x = x;
        this.y = y;
        name = "Tile: " +x+ " , " +y;
        type = TileType.plane;
        GetComponent<Renderer>().material.color = c;
    }

    public Color selected
    {
        get => GetComponent<Renderer>().material.color;
        set => GetComponent<Renderer>().material.color = value;
    }

    public TileType type
    {
        get => tiletype;
        set
        {
            tiletype = value;
            switch(tiletype)
            {
                case TileType.plane:
                    c = Color.green;
                    GetComponent<Renderer>().material.color = c;
                    break;
                case TileType.wall:
                    c = Color.black;
                    GetComponent<Renderer>().material.color = c;
                    break;
            }
        }
    }

    public int _x => x;
    public int _y => y;
}
