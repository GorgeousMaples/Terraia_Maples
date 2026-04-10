using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryManager : Singleton<InventoryManager>
{
    // 背包容量
    private int itemSize = 40;
    // 饰品数量
    private int accessorySize = 5;
    // 物品数组
    private Block[] blocks;
    // 声明委托
    public delegate void ChangeItem(int index, InventoryItem item, int count);
    // 声明事件
    public event ChangeItem OnItemChange;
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
        blocks = new Block[itemSize + accessorySize];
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
        SetItem(4, ItemType.石头, 20);
        // SetItem(5, ItemType.史莱姆凝胶, 10);
        // SetItem(6, ItemType.木材, 30);
        SetItem(10, ItemType.荆棘药水, 5);
        SetItem(11, ItemType.铁皮药水, 5);
        SetItem(12, ItemType.治疗药水, 5);
        SetItem(13, ItemType.敏捷药水, 5);
        SetItem(14, ItemType.恢复药水, 5);
        SetItem(20, ItemType.幸运马掌, 1);
        SetItem(21, ItemType.猛爪手套, 1);
    }

    // 设置物品
    public void SetItem(int index, InventoryItem item, int count)
    {
        // 数据验证
        if (index < 0 || index >= blocks.Length) return;
        count = count < 0 ? 0 : count;
        if (blocks[index] == null && item is not null && count != 0)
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
        OnItemChange?.Invoke(index, item, count);
    }

    // 根据枚举设置物品
    public void SetItem(int index, ItemType type, int count)
    {
        SetItem(index, itemDict[type], count);
    }

    // 给物品添加数量
    public void AddItem(int index, int num)
    {
        if (index < 0 || index >= blocks.Length || blocks[index] == null) return;
        SetItem(index, blocks[index].item, blocks[index].count + num);
    }
    
    // 给当前选中的物品添加数量
    public void AddSelectedItemCount(int num)
    {
        AddItem(selectedIndex, num);
    }
    
    // 根据物品类型添加数量
    public void AddItem(ItemType type, int num)
    {
        // 尝试在背包中找原有的
        if (blockDict.TryGetValue(type, out var block))
        {
            AddItem(block.index, num);
        }
        else
        {
            // 空位
            var nullIndex = -1;
            for (var i = 0; i < itemSize; i++)
            {
                if (blocks[i] != null) continue;
                nullIndex = i;
                break;
            }
            if (nullIndex == -1);
            SetItem(nullIndex, type, num);
        }
    }
    
    // 拾取物品
    public void PickupItem(DropItem dropItem)
    {
        AddItem(dropItem.item.type, dropItem.count);
        DropItemManager.instance.ReturnItem(dropItem);
    }
    
    // 交换物品（拖动 index1 与 index2 交换）
    public void SwapItem(int index1, int index2)
    {
        if (index1 == index2 || blocks[index1] == null) return;
        // 如果往饰品栏中移动，那么要求该物品是饰品
        if (IsAccessoryIndex(index2) && blocks[index1].item is not Accessory) return;
        // 饰品效果
        AccessoryEffect(index1, index2);
        // 一般来说，这里的 index1 的物品不为空，而 index2 的物品有可能为空
        if (blocks[index2] == null)
        {
            SetItem(index2, blocks[index1].item, blocks[index1].count);
            SetItem(index1, null, 0);
            // 更新字典
            blockDict[blocks[index2].item.type] = blocks[index2];
        }
        else
        {
            var item1 = blocks[index1].item;
            var count1 = blocks[index1].count;
            SetItem(index1, blocks[index2].item, blocks[index2].count);
            SetItem(index2, item1, count1);
            // 更新字典
            blockDict[blocks[index1].item.type] = blocks[index1];
            blockDict[blocks[index2].item.type] = blocks[index2];
        }
    }
    
    // 饰品效果管理
    private void AccessoryEffect(int index1, int index2)
    {
        var f1 = IsAccessoryIndex(index1);
        var f2 = IsAccessoryIndex(index2);
        // 如果都是饰品位或者都不是饰品位则直接结束
        if ((f1 && f2) || (!f1 && !f2)) return;
        // 找到其中的饰品
        var accessory = (blocks[index1].item as Accessory) ?? (blocks[index2].item as Accessory);
        if (f1)
        {
            accessory?.effect.OnRemove();
        }
        else
        {
            accessory?.effect.OnApply();
        }
    }

    public bool HasMaterial(ItemType type, int num)
    {
        return blockDict.TryGetValue(type, out var block) && block.count >= num;
    }
    
    // 判断某下标是否是饰品栏
    private bool IsAccessoryIndex(int i)
    {
        var index = i - 40;
        return index >= 0 && index < accessorySize;
    }
}
