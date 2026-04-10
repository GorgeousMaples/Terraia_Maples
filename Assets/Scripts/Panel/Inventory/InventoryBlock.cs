using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryBlock : 
    MonoBehaviour, 
    IBeginDragHandler, IDragHandler, IEndDragHandler,
    IPointerEnterHandler, IPointerExitHandler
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
    public int index { get; set; }
    // 堆叠数
    public int stackCount { get; private set; } = 0;
    // 物品类型
    public InventoryItem item { get; private set; }
    // 类型
    public ItemType itemType => item.type;
    // 原始图标大小
    private float size;
    
    // 被选择的图标
    [SerializeField] private Sprite selectedSprite;
    // 正常的图标
    [SerializeField] private Sprite normalSprite;
    
    /* 拖拽相关 */
    // 初始坐标
    private Vector3 originalPosition;
    // 是否允许拖拽
    [HideInInspector] public bool allowDrag = true;

    private void Awake()
    {
        button = GetComponent<Button>();
        size = itemImage.rectTransform.sizeDelta.y;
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
            SetSprite(item.icon);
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
    
    // 设置物品图标
    private void SetSprite(Sprite icon)
    {
        itemImage.sprite = icon;
        // 获取 Sprite 的原始尺寸
        var spriteSize = icon.rect.size;
    
        // 计算宽高比
        var aspectRatio = spriteSize.x / spriteSize.y;
    
        if (aspectRatio > 1) // 宽度 > 高度
        {
            // 保持宽度不变，调整高度保持比例
            itemImage.rectTransform.sizeDelta = new Vector2(size, size / aspectRatio);
        }
        else if (aspectRatio < 1) // 高度 > 宽度
        {
            // 保持高度不变，调整宽度保持比例
            itemImage.rectTransform.sizeDelta = new Vector2(size * aspectRatio, size);
        }
        else // 1:1 正方形
        {
            itemImage.rectTransform.sizeDelta = new Vector2(size, size);
        }
    }
    
    // 是否高亮边框
    public void HighlightBorder(bool isSelected)
    {
        if (isSelected)
        {
            borderImage.sprite = selectedSprite;
            ChangeBorderAlpha(1f);
        }
        else
        {
            borderImage.sprite = normalSprite;
            ChangeBorderAlpha(0.5f);
        }
    }
    
    // 修改边框的透明度
    private void ChangeBorderAlpha(float alpha)
    {
        var color = borderImage.color;
        color.a = alpha;
        borderImage.color = color;
    }
    
    /* 物品拖拽相关 */
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!allowDrag) return;
        originalPosition = itemImage.rectTransform.localPosition;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (!allowDrag) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            itemImage.rectTransform.parent as RectTransform, 
            eventData.position, 
            UIManager.instance.canvas.worldCamera, 
            out var localPoint
        );
        
        itemImage.rectTransform.localPosition = localPoint;
    }

    
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!allowDrag) return;
        var targetBlock = GetInventoryBlockUnderMouse(eventData.position);
        if (targetBlock is not null)
        {
            var i = targetBlock.index;
            InventoryManager.instance.SwapItem(index, targetBlock.index);
            UIManager.instance.gamePanel.inventoryBar.SelectItem(i);
        }
        // 还原图标位置
        itemImage.rectTransform.localPosition = originalPosition;
    }
    
    // 获取鼠标位置下的 InventoryBlock
    private InventoryBlock GetInventoryBlockUnderMouse(Vector2 screenPosition)
    {
        // 创建射线检测
        var pointerData = new PointerEventData(EventSystem.current)
        {
            position = screenPosition
        };
        
        // 收集所有射线检测结果
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);
        
        // 遍历结果，找到第一个 InventoryBlock
        foreach (var result in results)
        {
            // 跳过自己
            if (result.gameObject == gameObject) continue;
            // 检查父级
            var block = result.gameObject.GetComponentInParent<InventoryBlock>();
            if (block != null && block.gameObject != gameObject)
            {
                return block;
            }
        }
        
        return null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (item is null) return;
        UIManager.instance.tip.OnEnter(item.name);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UIManager.instance.tip.OnExit();
    }
}
