using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeathPanel : AbstactPanel
{
    public override PanelType type => PanelType.Death;
    
    // 重生按钮
    [SerializeField] private Button rebornButton;
    // 退出按钮
    [SerializeField] private Button menuButton;


    public override void OnChange()
    {
        // 暂停游戏时间
        Time.timeScale = 0f;
    }

    protected override void OnAwake()
    {
        rebornButton.onClick.AddListener(Reborn);
        menuButton.onClick.AddListener(() => UIManager.instance.ChangePanel(PanelType.Start));
    }

    private void Reborn()
    {
        GameManager.instance.Reborn();
        UIManager.instance.ChangePanel(PanelType.Game);
    }
}
