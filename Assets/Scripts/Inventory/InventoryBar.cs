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
    public ItemType selectedItem => selectedIndex >= 0 && selectedIndex < blocks.Length ? 
        blocks[selectedIndex].itemType : ItemType.NULL;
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
}
