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
    
    // 血条
    public Slider hpBar;
    // 挖掘进度条
    public Slider digBar;
    // 物品栏
    public InventoryBar inventoryBar;

    protected override void OnAwake()
    {
        
    }

    private void Update()
    {
        hpBar.value = player.health / player.maxHealth;
        digBar.value = GameManager.instance.digClock.t;
    }
}
