using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "TileClass", menuName = "Terraria/TileClass")]
public class TileClass : ScriptableObject
{
    // 瓦片类
    public TileBase tile;
    // 图层
    public Layers layer;
    // 是否可以破坏
    public bool isDestructible;
    // 可破坏的道具类型
    public List<FuncType> digList;
    // 破坏时间
    public float digTime;
    
    public int GetLayer()
    {
        return (int)layer;
    }

    public bool CanBeDug(ItemType itemType)
    {
        if (itemType == ItemType.NULL) return false;
        return digList.Any(func => GameManager.instance.itemDict[itemType].HasFunc(func));
    }
}

public enum Layers
{
    Addons, Background, Ground, Liquid
}
