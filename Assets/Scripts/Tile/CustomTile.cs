using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "CustomTile", menuName = "Terraria/CustomTile")]
public class CustomTile : RuleTile<CustomTile.Neighbor>
{
    public TileBase[] specifiedBlocks = new TileBase[4];
    
    public class Neighbor : RuleTile.TilingRule.Neighbor
    {
        public const int Any = 3;
        public const int Specified = 4;
        public const int NotSpecified = 5;
        public const int Air = 6;
    }

    public override bool RuleMatch(int neighbor, TileBase other)
    {
        return neighbor switch
        {
            3 => specifiedBlocks.Contains(other) || other == this,
            4 => specifiedBlocks.Contains(other),
            5 => !specifiedBlocks.Contains(other) && other != this,
            6 => other is null,
            _ => base.RuleMatch(neighbor, other)
        };
    }
}
