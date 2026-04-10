using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryBar : MonoBehaviour
{
    // 预制体
    [SerializeField] private InventoryBlock inventoryBlockPrefab;
    // 格子数组
    private InventoryBlock[] blocks = new InventoryBlock[10];
    // 被选择的下标
    public int selectedIndex { get; private set; } = -1;
    // 当前类型
    public InventoryItem selectedItem => selectedIndex >= 0 && selectedIndex < blocks.Length ? 
        blocks[selectedIndex].item : null;
    // 道具字典
    private Dictionary<ItemType, InventoryItem> itemDict => InventoryManager.instance.itemDict;
    // 玩家
    private Player player => GameManager.instance.player;

    private void Awake()
    {
        Init();
        // 添加委托
        InventoryManager.instance.OnItemChange += OnItemChange;
    }

    private void Update()
    {
        if (!GameManager.instance.isInit) return;
        // 检测数字键 0-9
        for (var i = 0; i <= 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0 + (i + 1) % 10))
            {
                SelectItem(blocks[i]);
            }
        }
    }

    private void Init()
    {
        // 初始化
        for (var i = 0; i < blocks.Length; i++)
        {
            blocks[i] = Instantiate(inventoryBlockPrefab, transform);
            blocks[i].SetIndex(i);
            blocks[i].Init(SelectItem);
        }
    }

    private void SelectItem(InventoryBlock block)
    {
        if (selectedIndex >= 0 && selectedIndex < blocks.Length)
        {
            blocks[selectedIndex].HighlightBorder(false);
        }
        selectedIndex = block.index;
        block.HighlightBorder(true);
        // 判断是否是工具需要设置图标
        if (block.item is not null && block.item.funcList.Contains(FuncType.剑))
        {
            var sprite = block.item.icon;
            player.EquipWeapon(sprite);
        }
        else
        {
            player.EquipWeapon(null);
        }
    }

    public void SelectItem(int index)
    {
        if (index < 0 || index >= blocks.Length) return;
        SelectItem(blocks[index]);
    }
    
    // 更改物品时的委托传播
    private void OnItemChange(int index, InventoryItem item, int count)
    {
        if (index < 0 || index >= blocks.Length) return;
        blocks[index].SetItem(item);
        blocks[index].SetStackCount(count);
    }
}
