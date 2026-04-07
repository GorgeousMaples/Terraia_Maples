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
    
    // 游戏面板
    public GamePanel gamePanel;
    
    // 面板字典
    private Dictionary<PanelType, AbstactPanel> panelDict = new();
    // 当前面板
    private AbstactPanel currentPanel;

    protected override void OnAwake()
    {
        panelDict.Add(gamePanel.type, gamePanel);
        ChangePanel(PanelType.Game);
    }

    // 切换面板
    public void ChangePanel(PanelType panelType)
    {
        if (currentPanel is not null)
        {
            if (currentPanel.type == panelType) return;
            currentPanel.gameObject.SetActive(false);
        }
        var targetPanel = panelDict[panelType];
        targetPanel.OnChange();
        targetPanel.gameObject.SetActive(true);
        currentPanel = targetPanel;
    }
}
