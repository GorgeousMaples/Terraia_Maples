using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryPanel : AbstactPanel
{
    public override PanelType type => PanelType.Inventory;
    
    // 背包栏
    public InventoryFrame inventoryFrame;
    // 合成栏
    public CraftFrame craftFrame;
    // 饰品栏
    public AccessoryBar accessoryBar;

    protected override void OnAwake() { }
    
    public override void OnChange()
    {
        // 暂停游戏时间
        Time.timeScale = 0f;
        
        // 更新合成参数
        craftFrame.UpdateCraft();
        // 刷新可合成表
        craftFrame.Refresh();
    }
    
}
