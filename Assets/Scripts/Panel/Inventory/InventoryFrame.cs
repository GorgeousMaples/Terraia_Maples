using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryFrame : MonoBehaviour
{
    // 预制体
    [SerializeField] private InventoryBlock inventoryBlockPrefab;
    // 格子数组
    private InventoryBlock[] blocks = new InventoryBlock[40];
    
    private void Awake()
    {
        Init();
        // 添加委托
        InventoryManager.instance.OnItemChange += OnItemChange;
    }

    private void Init()
    {
        // 初始化
        for (var i = 0; i < blocks.Length; i++)
        {
            blocks[i] = Instantiate(inventoryBlockPrefab, transform);
            blocks[i].SetIndex(i);
            blocks[i].Init(index => {});
        }
    }
    
    // 更改物品时的委托传播
    private void OnItemChange(int index, InventoryItem item, int count)
    {
        if (index < 0 || index >= blocks.Length) return;
        blocks[index].SetItem(item);
        blocks[index].SetStackCount(count);
    }
}
