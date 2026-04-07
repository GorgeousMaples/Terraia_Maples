using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryBlock : MonoBehaviour
{
    // 边框
    public Image borderImage;
    // 物品图标
    public Image itemImage;
    // 标号文本
    public TextMeshProUGUI indexText;
    // 堆叠数文本
    public TextMeshProUGUI stackText;
    // 按钮
    private Button button;
    // 下标
    public int index {get; private set;}
    // 堆叠数
    public int stackCount { get; private set; } = 0;
    // 物品类型
    public InventoryItem item { get; private set; }
    // 类型
    public ItemType itemType => item.type;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void Init(Action<InventoryBlock> action, InventoryItem item = null)
    {
        button.onClick.AddListener(() => action(this));
        SetItem(item);
    }

    public void SetItem(InventoryItem item)
    {
        if (item is null)
        {
            this.item = null;
            itemImage.enabled = false;
            SetStackCount(0);
        }
        else
        {
            if (!itemImage.enabled) itemImage.enabled = true;
            this.item = item;
            itemImage.sprite = item.icon;
        }
    }

    public void SetIndex(int i)
    {
        index = i;
        indexText.text = (i + 1).ToString();
    }

    public void SetStackCount(int i)
    {
        if (i <= 0)
        {
            item = null;
            itemImage.enabled = false;
            stackCount = 0;
            stackText.text = "";
        }
        else
        {
            stackCount = i;
            stackText.text = i > 1 ? i.ToString() : "";
        }
    }
}
