using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuffBlock : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // 图标
    [SerializeField] private Image image;
    // 倒计时文本
    [SerializeField] private TextMeshProUGUI timeText;
    // 类型
    private Buff buff;
    // 是否生效中
    private bool isEffect = false;
    // 倒计时
    private int time = 0;
    // 时钟
    private Clock clock = new(1);

    private void Update()
    {
        if (time == 0)
        {
            if (isEffect)
                Remove();
            return;
        }
        if (clock.IsReady())
        {
            time--;
            clock.Reset();
            UpdateTimeText();
        }
        clock.Tick();
        buff?.OnUpdate();
    }

    // 初始化药水效果
    public void Init(Buff buff)
    {
        this.buff = buff;
        image.sprite = buff.icon;
    }
    
    // 启用效果
    public void Apply(int duration)
    {
        isEffect = true;
        time = duration;
        buff.OnApply(); // 启用药水效果
        UpdateTimeText();
        gameObject.SetActive(true);
    }
    
    // 移除效果
    public void Remove()
    {
        isEffect = false;
        time = 0;
        buff.OnRemove();
        gameObject.SetActive(false);
    }
    
    // 更新文本
    private void UpdateTimeText()
    {
        var n1 = time % 10;
        var n2 = time % 60 / 10;
        var n3 = time / 60 % 10;
        var n4 = time / 600;
        timeText.text = $"{n4}{n3}:{n2}{n1}";
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buff is null) return;
        UIManager.instance.tip.OnEnter(buff.name);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UIManager.instance.tip.OnExit();
    }
}
