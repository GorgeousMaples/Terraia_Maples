using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DropItemManager : Singleton<DropItemManager>
{
    // 预制体
    [SerializeField] private DropItem dropItemPrefab;
    // 对象池
    private Pool<DropItem> pool;
    // 物品字典
    private Dictionary<ItemType, InventoryItem> itemDict => InventoryManager.instance.itemDict;

    protected override void OnAwake()
    {
        pool = new Pool<DropItem>(dropItemPrefab, transform);
    }

    public void GenerateItem(ItemType type, int count, Vector3 pos)
    {
        var obj = pool.Take(pos);
        obj.SetItem(itemDict[type], count);
        obj.AddForce();
    }

    public void ReturnItem(DropItem item)
    {
        pool.Return(item);
    }
}