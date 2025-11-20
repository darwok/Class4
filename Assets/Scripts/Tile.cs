using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{

    public enum TileType
    {
	    plane,
	    wall,
        woods
    }

    private int x;
    private int y;

    private Color c;
    private TileType tiletype;

    public Text costText;

    public int gCost;
    public Text gCostText;
    public Text hCostText;
    public int hCost;
    public int fCost{get{return gCost+hCost;}}

    public void Init(int x, int y)
    {
        this.x = x;
        this.y = y;
        name = "Tile: " +x+ " , " +y;
        type = TileType.plane;
        GetComponent<Renderer>().material.color = c;
        costText = GetComponentInChildren<Text>();
    }

    public string cost {get => costText.text; set => costText.text = value;}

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
                case TileType.woods:
                    c = Color.cyan;
                    GetComponent<Renderer>().material.color = c;
                    break;
            }
        }
    }

    public int _cost 
    {
        get
        {
            switch(tiletype)
            {
                case TileType.plane:
                    return 1;
                case TileType.woods:
                    return 4;
                default:
                    return 0;
            }
        }
    }

    public int _x => x;
    public int _y => y;
}
