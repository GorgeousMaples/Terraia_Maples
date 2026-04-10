using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Buff : MonoBehaviour
{
    // 类型
    public abstract BuffType type { get; }
    // 图标
    public Sprite icon;
    // 是否是负面效果
    public bool isDebuff;
    
    // 名字
    public string name => type.ToString();
    
    // 玩家
    protected Player player => GameManager.instance.player;

    // 抽象方法
    public abstract void OnApply();
    public abstract void OnUpdate();
    public abstract void OnRemove();
}
