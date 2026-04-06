using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "OreClass", menuName = "Terraria/OreClass")]
public class OreClass : TileClass
{
    // 生成频率
    [field: SerializeField, Range(0, 1)] public float frequence { get; private set; }
    // 生成半径
    [field: SerializeField, Range(0, 1)] public float radius { get; private set; }
    // 最小生成高度
    [field: SerializeField] public int minY { get; private set; }
    // 最大生成高度
    [field: SerializeField] public int maxY { get; private set; }
    // 偏移量
    [field: SerializeField] public float offset { get; private set; }
}
