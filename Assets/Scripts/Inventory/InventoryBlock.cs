using System;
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
    private int index;
    // 堆叠数
    public int stackCount { get; private set; } = 0;
    // 物品类型
    public InventoryItem item { get; private set; }
    // 类型
    public ItemType itemType => item.type;

    public void Init(Action<int> action)
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(() => action(index));
        SetItem(null);
    }

    public void SetItem(InventoryItem item)
    {
        if (item is null)
        {
            this.item = null;
            itemImage.enabled = false;
            SetStack(0);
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

    public void SetStack(int i)
    {
        stackCount = i;
        stackText.text = i > 1 ? i.ToString() : "";
    }

    public void AddStack(int i)
    {
        if (stackCount + i > 0) SetStack(stackCount + i);
        else SetItem(null);
    }
}
