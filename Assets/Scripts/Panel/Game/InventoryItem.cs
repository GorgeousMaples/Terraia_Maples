using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "InventoryItem", menuName = "Terraria/InventoryItem")]
public class InventoryItem : ScriptableObject
{
    // 类型枚举
    public ItemType type;
    // 图标
    public Sprite icon;
    // 可放置物的瓦片（不一定能放置）
    public TileClass placeTile;
    // 功能集合
    public List<FuncType> funcList = new();
    // 道具名
    public string name => type.ToString();
    
    public bool HasFunc(FuncType func)
    {
        return funcList.Contains(func);
    }
}
