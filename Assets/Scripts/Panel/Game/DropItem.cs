using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DropItem : MonoBehaviour
{
    // 掉落物图标
    private SpriteRenderer sr;
    // 刚体
    private Rigidbody2D rb;
    // 掉落物
    [HideInInspector] public InventoryItem item;
    // 掉落数量
    [HideInInspector] public int count;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetItem(InventoryItem item, int count)
    {
        sr.sprite = item.icon;
        this.item = item;
        this.count = count;
    }

    public void AddForce()
    {
        rb.AddForce(new Vector2(3f, 5f), ForceMode2D.Impulse);
    }
}