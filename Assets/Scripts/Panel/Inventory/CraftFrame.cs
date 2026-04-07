using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CraftFrame : MonoBehaviour
{
    // 预制体
    [SerializeField] private InventoryBlock inventoryBlockPrefab;
    // 被选择的图标
    [SerializeField] private Sprite selectedSprite;
    // 正常的图标
    [SerializeField] private Sprite normalSprite;
    
    // 合成表列表
    private List<CraftRule> rules;
    // 合成表字典
    private Dictionary<ItemType, CraftRule> ruleDict;
    // 对象池
    // private Pool<InventoryBlock> pool;
    // 合成块数组
    private InventoryBlock[] blocks;
    // 当前被选择的合成表
    private InventoryBlock selectedBlock;
    
    // 周围是否有合成台
    private bool hasCraft;
    // 周围是否有熔炉
    private bool hasFurnace;
    // 周围是否有铁砧
    private bool hasAnvil;
    
    private void Awake()
    {
        rules = Resources.LoadAll<CraftRule>("CraftRules").ToList();
        ruleDict = rules.ToDictionary(rule => rule.targetItem.type, rule => rule);
        blocks = new InventoryBlock[rules.Count];
        Init();
        // pool = new Pool<InventoryBlock>(inventoryBlockPrefab, transform);
    }

    private void Init()
    {
        for (var i = 0; i < rules.Count; i++)
        {
            var rule = rules[i];
            var block = Instantiate(inventoryBlockPrefab, transform);
            block.Init(OnClick, rule.targetItem);
            block.name = rule.targetItem.name;
            block.allowDrag = false; // 不允许拖拽
            blocks[i] = block;
        }
    }

    // 刷新可合成表
    public void Refresh()
    {
        // 遍历所有规则
        for (var i = 0; i < rules.Count; i++)
        {
            var rule = rules[i];
            // 是否满足合成条件
            var flag = CanCraft(rule);
            blocks[i].gameObject.SetActive(flag);
        }
    }
    
    // 点击物品时
    private void OnClick(InventoryBlock block)
    {
        if (selectedBlock != block)
        {
            if (selectedBlock is not null)
            {
                selectedBlock.borderImage.sprite = normalSprite;
            }
            selectedBlock = block;
            selectedBlock.borderImage.sprite = selectedSprite;
        }
        else
        {
            selectedBlock.borderImage.sprite = normalSprite;
            selectedBlock = null;
            CraftItem(block.itemType);
        }
    }
    
    // 是否可以合成
    private bool CanCraft(CraftRule rule)
    {
        if (rule.craftType == CraftType.工作台 && !hasCraft) return false;
        if (rule.craftType == CraftType.熔炉 && !hasFurnace) return false;
        if (rule.craftType == CraftType.铁砧 && !hasAnvil) return false;
        // 判断是否满足所有材料需求
        return rule.materials.All(material => 
            InventoryManager.instance.HasMaterial(material.item.type, material.count));
    }
    
    // 制作物品
    private void CraftItem(ItemType type)
    {
        if (ruleDict.TryGetValue(type, out var rule))
        {
            foreach (var material in rule.materials)
            {
                InventoryManager.instance.AddItemCount(material.item.type, -material.count);
            }
            InventoryManager.instance.AddItemCount(type, 1);
            Refresh();
        }
    }
    
    // 更新周围情况
    public void UpdateCraft()
    {
        // 更新参数
        GameManager.instance.UpdateCraft(out hasCraft, out hasFurnace, out hasAnvil);
    }
}
