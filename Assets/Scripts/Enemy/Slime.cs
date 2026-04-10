using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Slime : Enemy, IAttacker, IDamageable
{
    // 伤害
    private float damage = 5f;
    // 移动速度
    private float moveSpeed = 4f;
    // 跳跃力量
    private float jumpForce = 2f;
    // 最大血量
    protected override float maxHealth => 50f;
    
    // 地面检测器
    [SerializeField] private Collider2D groundCollider;
    // 血条
    [SerializeField] private Slider hpBar;
    // 刚体
    private Rigidbody2D rb;
    // 贴图
    private SpriteRenderer sr;
    
    // 地面图层
    private int groundLayer;
    // 是否着地
    private bool isGround => groundCollider.IsTouchingLayers(groundLayer);
    // 是否正在受击
    private bool isAttcked = false;
    // 无敌时间计时器
    private Clock invinClock = new(0.3f, true);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        groundLayer = LayerMask.GetMask("Ground");
        health = maxHealth;
    }

    private void Update()
    {
        Trace();
        Die();
        hpBar.value = health / maxHealth;
        if (!invinClock.IsReady()) invinClock.Tick();
    }

    public override void Init()
    {
        // 重置血量
        health = maxHealth;
        // 恢复图标颜色
        sr.color = Color.white;
    }
    
    // 实现接口中的方法
    public float Attack(RoleType role, out Vector2 force)
    {
        force = rb.velocity + new Vector2(0, 7f);
        return damage;
    }
    // 被攻击
    public void OnAttacked(IAttacker attacker)
    {
        if (!invinClock.IsReady()) return;
        var damage = attacker.Attack(role, out var force);
        health -= damage;
        rb.AddForce(force, ForceMode2D.Impulse);
        StartCoroutine(UIManager.FlashRoutine(sr));
        invinClock.Reset();
    }
    // 接口中的抽象属性
    public RoleType role => base.role;

    // 追踪算法
    private void Trace()
    {
        if (player is null)
        {
            if (rb.velocity.x != 0) 
                rb.velocity = new Vector2(0, rb.velocity.y);
            return;
        }
        // 方向
        var dir = player.transform.position.x > transform.position.x ? 1 : -1;
        sr.flipX = dir == 1;
        // 着地了才能移动
        if (isGround && invinClock.IsReady())
        {
            rb.velocity = new Vector2(dir * moveSpeed, rb.velocity.y);
        }
        
        // 检测移动方向上的一定距离是否有地面碰撞体
        var hit = Physics2D.Raycast(
            new Vector2(transform.position.x, transform.position.y), 
            new Vector2(dir, 0), 
            1.5f, 
            groundLayer
        );
        
        // 跳跃
        if (hit.collider is not null && hit.collider != player.coll && isGround)
        {
            // 施加跳跃力
            rb.AddForce(new Vector2(0, 1f * jumpForce), ForceMode2D.Impulse);
        }
    }
    
    // 死亡
    private void Die()
    {
        if (health != 0) return;
        EnemyManger.instance.ReturnEnemy(this);
        // 生成掉落物
        var count = Random.Range(0, 4);
        if (count == 0) return;
        // 掉落史莱姆凝胶
        DropItemManager.instance.GenerateItem(ItemType.史莱姆凝胶, count, transform.position);
    }
    


    private void OnTriggerEnter2D(Collider2D other)
    {
        // 获取攻击者
        var attacker = other.gameObject.GetComponent<IAttacker>();
        if (attacker is null || attacker.role == RoleType.怪物) return;
        OnAttacked(attacker);
    }
}
