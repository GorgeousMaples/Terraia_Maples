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
    
    public bool HasFunc(FuncType func)
    {
        return funcList.Contains(func);
    }

    public string GetName()
    {
        return type.ToString();
    }
}

// 功能类型
public enum FuncType
{
    剑, 镐, 斧, 方块, 药水, 食物
}

// 道具类型
public enum ItemType
{
    铁剑, 铁镐, 铁斧, 泥土, 石头, 铁矿, 铁锭, 木头, 史莱姆粘液, NULL
}