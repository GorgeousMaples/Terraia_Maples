using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/**
 * 饰品效果抽象类
 */
public abstract class AccessoryEffect : MonoBehaviour
{
    // 玩家
    protected Player player => GameManager.instance.player;
    
    /* 抽象方法（生命周期函数） */ 
    public abstract void OnApply();
    public abstract void OnRemove();
}
