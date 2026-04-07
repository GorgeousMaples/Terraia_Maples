using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    // 刚体
    private Rigidbody2D rb;
    // 碰撞
    private Collider2D coll;
    // 动画控制器
    private Animator animator;
    // 贴图
    private SpriteRenderer sr;
    
    // 移动速度
    [SerializeField] private float moveSpeed = 5.0f;
    // 跳跃力量
    [SerializeField] private float jumpForce = 5.0f;
    
    // 地面检测器
    [SerializeField] private Collider2D groundCollider;
    // 物品拾取触发器
    [SerializeField] private Collider2D pickupCollider;
    
    // 上一个拾取的物体
    private DropItem lastPickup;
    
    // 是否着地
    private bool isGround => groundCollider.IsTouchingLayers(LayerMask.GetMask("Ground"));
    
    // 最大生命值
    public float maxHealth { get; private set; } = 100f;
    // 生命值
    private float _health = 50f;
    public float health
    {
        get => _health;
        private set => _health = Mathf.Clamp(value, 0f, maxHealth);
    }
    
    /* 回血相关 */
    // 是否正在战斗
    private bool isFighting = false;
    // 是否正在移动
    private bool isMoving => rb.velocity != Vector2.zero;
    // 回血计数器
    private Clock healClock = new(1, true);
    
    /* 坠落相关 */
    private bool isFalling = false;
    // 开始降落的高度
    private float startFallHeight;
    // 安全高度
    private float safeHeight = 5f;
    // 致死高度
    private float fatalHeight = 15f; 

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        Move();
        Heal();
        Fall();
    }

    // 移动
    private void Move()
    {
        // 移动
        var x = Input.GetAxisRaw("Horizontal");
        sr.flipX = x > 0;
        rb.velocity = new Vector2(x * moveSpeed, rb.velocity.y);
        
        // 跳跃
        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            rb.AddForce(new Vector2(rb.velocity.x, jumpForce), ForceMode2D.Impulse);
        }
    }

    // 自动回血
    private void Heal()
    {
        if (isFighting || health == maxHealth) return;
        // 一秒一回血
        if (healClock.IsReady())
        {
            var h = isMoving ? 1f : 1.5f; // 休息时回复更快
            health += h;
            healClock.Reset();
        }
        else
        {
            healClock.Tick();
        }
    }
    
    // 坠落检测
    private void Fall()
    {
        if (!isGround && !isFalling && rb.velocity.y < 0.1f)
        {
            isFalling = true;
            startFallHeight = transform.position.y;
        }
        else if (isGround && isFalling)
        {
            isFalling = false;
            var fallHeight = startFallHeight - transform.position.y;
            
            // 判断是否需要扣血
            if (fallHeight > safeHeight)
            {
                // 核心计算
                var t = Mathf.Clamp01((fallHeight - safeHeight) / (fatalHeight - safeHeight));
                var damagePercent = 10f + 90f * t * t * t;  // 10%-100%
                // Debug.Log("摔伤:" + fallHeight + "m : " + damagePercent);
                health -= damagePercent / 100f * health;
            }
        }
        else if (isFalling && rb.velocity.y > 0.1f)
        {
            // 如果被什么托起，则重新计算下落
            isFalling = false;
        }
    }
    
    // 拾取
    private void OnTriggerEnter2D(Collider2D other)
    {
        var item = other.gameObject.GetComponent<DropItem>();
        if (item is null || lastPickup == item) return;
        lastPickup = item;
        InventoryManager.instance.PickupItem(item);
    }
}
