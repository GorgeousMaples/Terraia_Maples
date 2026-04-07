using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryManager : Singleton<InventoryManager>
{
    // 物品数组
    private Block[] blocks = new Block[40];
    // 声明委托
    public delegate void OnItemChange(int index, InventoryItem item, int count);
    // 声明事件
    public event OnItemChange onItemChange;
    // 物品字典
    public Dictionary<ItemType, InventoryItem> itemDict;
    // 背包字典（根据类型快速找到物品在背包中的位置）
    public Dictionary<ItemType, Block> blockDict = new();
    // 当前被选中物品的下标
    public int selectedIndex => UIManager.instance.gamePanel.inventoryBar.selectedIndex;
    
    // 物品块
    public class Block
    {
        // 物品下标
        public int index;
        // 物品项
        public InventoryItem item;
        // 物品数
        public int count;

        public Block(int index, InventoryItem item, int count)
        {
            this.item = item;
            this.count = count;
            this.index = index;
        }
    }
    
    protected override void OnAwake()
    {
        // 导入物品
        itemDict = Resources.LoadAll<InventoryItem>("Items")
            .ToDictionary(i => i.type, i => i);
    }

    private void Start()
    {
        SetItem(0, ItemType.铁剑, 1);
        SetItem(1, ItemType.铁斧, 1);
        SetItem(2, ItemType.铁镐, 1);
        SetItem(3, ItemType.泥土, 20);
    }

    // 设置物品
    public void SetItem(int index, InventoryItem item, int count)
    {
        // 数据验证
        if (index < 0 || index >= blocks.Length) return;
        count = count < 0 ? 0 : count;
        if (blocks[index] == null && item is not null)
        {
            blocks[index] = new Block(index, item, count);
            blockDict[item.type] = blocks[index];
        }
        else if (count == 0 || item is null)
        {
            if (blocks[index] == null) return;
            blockDict.Remove(blocks[index].item.type);
            blocks[index] = null;
        }
        else
        {
            blocks[index].item = item;
            blocks[index].count = count;
        }
        // 执行事件
        onItemChange?.Invoke(index, item, count);
    }

    // 根据枚举设置物品
    public void SetItem(int index, ItemType type, int count)
    {
        SetItem(index, itemDict[type], count);
    }

    // 给物品添加数量
    public void AddItemCount(int index, int num)
    {
        if (index < 0 || index >= blocks.Length || blocks[index] == null) return;
        SetItem(index, blocks[index].item, blocks[index].count + num);
    }
    
    // 给当前选中的物品添加数量
    public void AddSelectedItemCount(int num)
    {
        AddItemCount(selectedIndex, num);
    }
    
    // 拾取物品
    public bool PickupItem(DropItem dropItem)
    {
        var itemType = dropItem.item.type;
        // 尝试在背包中找原有的
        if (blockDict.TryGetValue(itemType, out var pair))
        {
            AddItemCount(pair.index, dropItem.count);
        }
        else
        {
            // 空位
            var nullIndex = -1;
            for (var i = 0; i < blocks.Length; i++)
            {
                if (blocks[i] != null) continue;
                nullIndex = i;
                break;
            }
            if (nullIndex == -1) return false;
            SetItem(nullIndex, dropItem.item, dropItem.count);
        }
        DropItemManager.instance.ReturnItem(dropItem);
        return true;
    }
}
