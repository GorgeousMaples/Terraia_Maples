using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstactPanel : MonoBehaviour
{
    // 面板类型
    public abstract PanelType type { get; }
    // 画布
    [HideInInspector] public CanvasGroup canvasGroup;
    // 切换到该面板时调用
    public abstract void OnChange();

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        SetVisible(false);
        OnAwake();
    }

    public void SetVisible(bool visible)
    {
        var alpha = visible ? 1f : 0f;
        canvasGroup.alpha = alpha;
        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;
    }
    
    protected abstract void OnAwake();
}


