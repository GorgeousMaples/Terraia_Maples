using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "TileAtlas", menuName = "Terraria/TileAtlas")]
public class TileAtlas : ScriptableObject
{
    public TileClass surfaceBlock1;
    public TileClass surfaceBlock2;
    public TileClass stoneBlock;
    public TileClass surfaceWall;
    public TileClass stoneWall;
    public TileClass plant;
    public TileClass tree;
}
