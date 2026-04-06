using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "newtileclass", menuName = "Tile Class")]
public class TileClass : ScriptableObject
{
    public string tileName;
    public Sprite[] tileSprites;
    public Color tileCol;
    public bool isSolid;
    public int layer;
}
