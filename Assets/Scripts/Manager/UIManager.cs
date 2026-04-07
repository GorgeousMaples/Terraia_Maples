using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class UIManager : Singleton<UIManager>
{
    // 玩家实例
    private Player player => GameManager.instance.player;
    // 画布示例
    public Canvas canvas;
    // 键盘控制
    private PlayerInput.GamePlayActions actions => GameManager.instance.actions;
    
    // 游戏面板
    public GamePanel gamePanel;
    // 背包面板
    public InventoryPanel inventoryPanel;
    
    // 面板字典
    private Dictionary<PanelType, AbstactPanel> panelDict = new();
    // 当前面板
    private AbstactPanel currentPanel;

    protected override void OnAwake()
    {
        panelDict.Add(gamePanel.type, gamePanel);
        panelDict.Add(inventoryPanel.type, inventoryPanel);
        ChangePanel(PanelType.Game);
    }

    private void Update()
    {
        if (currentPanel.type == PanelType.Game)
        {
            if (actions.OpenInventory.WasPressedThisFrame())
            {
                ChangePanel(PanelType.Inventory);
            }
        }
        else if (currentPanel.type == PanelType.Inventory)
        {
            if (actions.OpenInventory.WasPressedThisFrame())
            {
                ChangePanel(PanelType.Game);
            }
        }
    }

    // 切换面板
    private void ChangePanel(PanelType panelType)
    {
        if (currentPanel is not null)
        {
            if (currentPanel.type == panelType) return;
            currentPanel.SetVisible(false); // 隐藏
        }
        var targetPanel = panelDict[panelType];
        targetPanel.OnChange();
        targetPanel.SetVisible(true); // 显示
        currentPanel = targetPanel;
    }
}
