using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Tip : MonoBehaviour
{
    // 文本
    private TextMeshProUGUI label;
    // 矩形位置
    private RectTransform rect;
    // 是否悬挂
    private bool isHovering = false;
    // 便宜量
    private Vector3 offset = new Vector3(20, -20, 0);
    
    public void Init()
    {
        label = GetComponent<TextMeshProUGUI>();
        rect = GetComponent<RectTransform>();
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!isHovering) return;
        rect.position = Input.mousePosition + offset;
    }

    // 当鼠标进入某组件
    public void OnEnter(string text)
    {
        label.text = text;
        isHovering = true;
        gameObject.SetActive(true);
    }

    // 当鼠标移出
    public void OnExit()
    {
        isHovering = false;
        gameObject.SetActive(false);
    }
}
