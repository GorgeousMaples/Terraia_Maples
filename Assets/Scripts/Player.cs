using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour, IDamageable
{
    // 刚体
    private Rigidbody2D rb;
    // 碰撞
    public Collider2D coll;
    // 动画控制器
    private Animator animator;
    // 贴图
    private SpriteRenderer sr;
    
    // 身份
    private RoleType role = RoleType.玩家;
    
    // 移动速度
    public float moveSpeed { get; set; } = 7f;
    // 跳跃力量
    public float jumpForce { get; set; } = 12f;
    // 防御值
    public float defense { get; set; } = 0;
    
    // 地面检测器
    [SerializeField] private Collider2D groundCollider;
    // 物品拾取触发器
    [SerializeField] private Collider2D pickupCollider;
    
    // 武器
    public Weapon weapon;
    // 动作键盘映射
    private PlayerInput.GamePlayActions actions => GameManager.instance.actions;
    // 当前选择的物品
    private InventoryItem selectedItem => UIManager.instance.gamePanel.inventoryBar.selectedItem;
    
    // 上一个拾取的物体
    private DropItem lastPickup;
    
    // 是否着地
    private bool isGround => groundCollider.IsTouchingLayers(LayerMask.GetMask("Ground"));
    
    // 最大生命值
    public float maxHealth { get; private set; } = 100f;
    // 生命值
    private float _health = 100f;
    public float health
    {
        get => _health;
        set => _health = Mathf.Clamp(value, 0f, maxHealth);
    }
    
    /* 回血相关 */
    // 是否正在战斗
    private bool isFighting = false;
    // 是否正在移动
    private bool isMoving => rb.velocity != Vector2.zero;
    // 是否正在奔跑（只有水平速度）
    private bool isRunning = false;
    // 回血计数器
    private Clock healClock = new(1, true);
    // 是否允许使用回血道具
    public bool allowHeal { get; set; } = true;
    
    /* 坠落相关 */
    private bool isFalling = false;
    // 开始降落的高度
    private float startFallHeight;
    // 安全高度
    private float safeHeight = 5f;
    // 致死高度
    private float fatalHeight = 15f;
    
    /* 攻击相关 */
    // 无敌时间计时器
    private Clock invinClock = new(1, true);
    // 受击后回血计时器
    private Clock canHealClock = new(5, true);
    
    /* buff 相关 */
    // 是否有荆棘
    public bool isThorn { get; set; } = false;
    // 是否免疫摔伤
    public bool isIgnoreFall { get; set; } = false;
    // 荆棘类
    private class Thorn : IAttacker
    {
        public float Attack(RoleType role, out Vector2 force)
        {
            force = Vector2.zero;
            // 荆棘造成 2 点伤害
            return 2f;
        }

        public RoleType role => RoleType.玩家;
    }
    // 荆棘
    private Thorn thorn = new();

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
        Slash();
        Die();
        if (!invinClock.IsReady()) invinClock.Tick();
        if (!canHealClock.IsReady()) canHealClock.Tick();
    }

    // 移动
    private void Move()
    {
        // 移动
        var x = Input.GetAxisRaw("Horizontal");
        // sr.flipX = x > 0;
        if (x != 0)
        {
            if (!isRunning)
            {
                animator.SetBool("IsRun", true);
                isRunning = true;
            }
            transform.localScale = new Vector3(x > 0 ? -1 : 1, 1, 1);
            rb.velocity = new Vector2(x * moveSpeed, rb.velocity.y);
        }
        else if (isRunning)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            animator.SetBool("IsRun", false);
            isRunning = false;
        }
        
        
        // 跳跃
        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            rb.AddForce(new Vector2(rb.velocity.x, jumpForce), ForceMode2D.Impulse);
        }
    }

    // 自动回血
    private void Heal()
    {
        if (isFighting || health == maxHealth || !canHealClock.IsReady()) return;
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
            if (!isIgnoreFall && fallHeight > safeHeight)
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
    
    // 使用武器
    private void Slash()
    {
        if (!weapon.isActive || weapon.isSlashing || !actions.Slash.WasPressedThisFrame()) return;
        weapon.Slash();
    }
    
    // 死亡
    private void Die()
    {
        if (health == 0)
        {
            // 切换到死亡面板
            UIManager.instance.ChangePanel(PanelType.Death);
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
    
    // 被攻击检测
    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.otherCollider != coll) return;
        if (!invinClock.IsReady()) return;
        // 受击
        var attacker = other.gameObject.GetComponent<IAttacker>();
        if (attacker is null) return;
        OnAttacked(attacker);
        // 荆棘
        if (!isThorn) return;
        var enemy = other.gameObject.GetComponent<IDamageable>();
        enemy?.OnAttacked(thorn);
    }
    
    // 装备武器
    public void EquipWeapon(Sprite sprite)
    {
        if (sprite is null)
        {
            if (weapon.isActive) weapon.SetActive(false);
        }
        else
        {
            // weapon.SetSprite(sprite);
            if (!weapon.isActive) weapon.SetActive(true);
        }
    }
    
    // 被攻击
    public void OnAttacked(IAttacker attacker)
    {
        var damage = attacker.Attack(role, out var force);
        // 根据防御值计算伤害
        var reduction = Mathf.Max(1, damage - defense * 0.5f);
        health -= reduction;
        rb.AddForce(force, ForceMode2D.Impulse);
        StartCoroutine(UIManager.FlashRoutine(sr));
        invinClock.Reset();
        canHealClock.Reset();
    }
}
