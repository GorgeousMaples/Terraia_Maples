using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PausePanel : AbstactPanel
{
    public override PanelType type => PanelType.Pause;
    
    // 返回按钮
    [SerializeField] private Button returnButton;
    // 退出按钮
    [SerializeField] private Button menuButton;
    // 退出按钮
    [SerializeField] private Button closeButton;


    public override void OnChange()
    {
        // 暂停游戏时间
        Time.timeScale = 0f;
    }

    protected override void OnAwake()
    {
        returnButton.onClick.AddListener(() => UIManager.instance.ChangePanel(PanelType.Game));
        menuButton.onClick.AddListener(() => UIManager.instance.ChangePanel(PanelType.Start));
        closeButton.onClick.AddListener(Application.Quit);
    }
}
