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
    // 被选择的图标
    [SerializeField] private Sprite selectedSprite;
    // 正常的图标
    [SerializeField] private Sprite normalSprite;
    // 被选择的下标
    private int selectedIndex = -1;
    // 当前类型
    public InventoryItem selectedItem => selectedIndex >= 0 && selectedIndex < blocks.Length ? 
        blocks[selectedIndex].item : null;
    // 道具字典
    private Dictionary<ItemType, InventoryItem> itemDict => GameManager.instance.itemDict;

    private void Awake()
    {
        Init();
    }

    private void Start()
    {
        SetItem(0, ItemType.铁剑, 1);
        SetItem(1, ItemType.铁斧, 1);
        SetItem(2, ItemType.铁镐, 1);
        SetItem(3, ItemType.泥土, 20);
    }

    private void Update()
    {
        // 检测数字键 0-9
        for (var i = 0; i <= 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0 + (i + 1) % 10))
            {
                SelectItem(i);
            }
        }
    }

    private void Init()
    {
        // 初始化
        for (var i = 0; i < 10; i++)
        {
            blocks[i] = Instantiate(inventoryBlockPrefab, transform);
            blocks[i].SetIndex(i);
            blocks[i].Init(SelectItem);
        }
    }

    private void SelectItem(int index)
    {
        if (selectedIndex >= 0 && selectedIndex < blocks.Length)
            blocks[selectedIndex].borderImage.sprite = normalSprite;
        selectedIndex = index;
        blocks[index].borderImage.sprite = selectedSprite;
    }

    private void SetItem(int index, ItemType item, int count)
    {
        blocks[index].SetItem(itemDict[item]);
        blocks[index].SetStack(count);
    }

    // 添加当前物品的数量
    public void AddCurStack(int num)
    {
        if (selectedIndex < 0 || selectedIndex >= blocks.Length) return;
        blocks[selectedIndex].AddStack(num);
    }
    
    // 拾取物品
    public bool PickupItem(DropItem dropItem)
    {
        var itemType = dropItem.item.type;
        // 空位
        var nullIndex = -1;
        // 拾取物位
        var itemIndex = -1;
        for (var i = 0; i < blocks.Length; i++)
        {
            var block = blocks[i];
            if (block.item is null)
            {
                if (nullIndex == -1) nullIndex = i;
            }
            else
            {
                if (block.itemType == itemType) itemIndex = i;
            }
            if (nullIndex != -1 && itemIndex != -1) break;
        }

        if (itemIndex == -1 && nullIndex == -1) return false;

        if (itemIndex != -1)
        {
            blocks[itemIndex].AddStack(dropItem.count);
        } 
        else if (nullIndex != -1)
        {
            blocks[nullIndex].SetItem(dropItem.item);
            blocks[nullIndex].AddStack(dropItem.count);
        }
        DropItemManager.instance.ReturnItem(dropItem);
        return true;
    }
}
