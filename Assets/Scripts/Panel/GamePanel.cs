using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePanel : AbstactPanel
{
    public override PanelType type => PanelType.Game;
    
    // 玩家血条
    public Slider hpBar;
    // 挖掘进度条
    public Slider digBar;
    // 物品栏
    public InventoryBar inventoryBar;
    // buff 栏
    public BuffBar buffBar;
    // 饰品栏
    public AccessoryBar accessoryBar;
    // 生成僵尸
    public Button zombieButton;
    
    // 玩家实例
    private Player player => GameManager.instance.player;

    protected override void OnAwake() { }

    private void Start()
    {
        zombieButton.onClick.AddListener(GameManager.instance.GenerateEnemy);
    }

    public override void OnChange()
    {
        // 恢复游戏时间
        Time.timeScale = 1f;
    }
    
    private void Update()
    {
        if (player is null) return;
        hpBar.value = player.health / player.maxHealth;
        digBar.value = GameManager.instance.digClock.t;
    }
}
