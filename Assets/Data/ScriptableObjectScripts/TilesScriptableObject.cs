using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "TilesScriptableObject", menuName = "Scriptable Objects/TilesScriptableObject")]
public class TilesScriptableObject : ScriptableObject
{
    public List<Tile> skippableTiles;

    [Header("Puzzle Element Tiles")]
    public Tile blankType;
    public Tile chestType;
    public Tile healthType;
    public Tile wandPedestalType;
    public Tile bootsPedestalType;
    public Tile lyrePedestalType;
    public Tile pedestalType;
    public Tile notesType;

    public Tile meltableTile;
    public Tile meltedType;

    public Tile decorationType;
    public Tile decorationBloomedType;
}
