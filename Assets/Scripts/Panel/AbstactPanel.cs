using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstactPanel : MonoBehaviour
{
    // 面板类型
    public PanelType type;
    // 切换到该面板时调用
    public abstract void OnChange();
}

// 面板枚举
public enum PanelType
{
    Start, Game, Inventory
}
