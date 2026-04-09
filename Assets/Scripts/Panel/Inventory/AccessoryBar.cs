using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AccessoryBar : MonoBehaviour
{
    // 预制体
    [SerializeField] private InventoryBlock inventoryBlockPrefab;
    // 格子数组（最多 5 个饰品）
    private InventoryBlock[] blocks = new InventoryBlock[5];

    private void Awake()
    {
        for (var i = 0; i < blocks.Length; i++)
        {
            blocks[i] = Instantiate(inventoryBlockPrefab, transform);
            blocks[i].index = i + 40; // 这里不调用方法是因为只用设置值，不用设置 text
            blocks[i].Init(index => {});
        }
        // 添加到事件传播链
        InventoryManager.instance.OnItemChange += OnItemChange;
    }
    
    private void OnItemChange(int i, InventoryItem item, int count)
    {
        // 饰品的下标是 40 ~ 45
        var index = i - 40;
        if (index < 0 || index >= blocks.Length) return;
        blocks[index].SetItem(item);
        blocks[index].SetStackCount(count);
    }
}
