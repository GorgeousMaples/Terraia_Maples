using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Potion", menuName = "Terraria/Potion")]
public class Potion : InventoryItem
{
    // buff 类型
    public BuffType buffType;
    // 持续时间
    public int duration;
    // 是否是回复型药水
    public bool isHealType;
    
    // 喝药水
    public void Drink()
    {
        UIManager.instance.gamePanel.buffBar.ApplyBuff(buffType, duration);
    }
}
