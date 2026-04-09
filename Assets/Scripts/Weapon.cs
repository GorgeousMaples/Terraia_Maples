using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour, IAttacker
{
    // 武器图标渲染器
    [SerializeField] private SpriteRenderer sr;
    // 武器碰撞体
    [SerializeField] private Collider2D coll;
    // 动画器
    [SerializeField] private Animator animator;
    
    // 是否活跃
    public bool isActive => gameObject.activeInHierarchy;
    // 设置活跃
    public void SetActive(bool active)
    {
        gameObject.SetActive(active);
        isSlashing = false;
        var dir = player.transform.localScale.x > 0 ? 1 : -1;
        transform.rotation = Quaternion.Euler(0f, 0f, dir * 30f);
    }
    // 玩家
    private Player player => GameManager.instance.player;
    // 朝向
    private int dir => player.transform.localScale.x > 0 ? -1 : 1;

    // 设置图标
    public void SetSprite(Sprite sprite) => sr.sprite = sprite;
    // 是否攻击中
    public bool isSlashing { get; private set; } = false;

    private float damage = 10f;
    public RoleType role => RoleType.玩家;
    
    /* 动画方法 */
    public void StartSlash()
    {
        coll.enabled = true;
        isSlashing = true;
    }

    public void EndSlash()
    {
        coll.enabled = false;
        isSlashing = false;
    }

    private void Awake()
    {
        // 先关闭碰撞体
        coll.enabled = false;
    }
    
    // 播放动画
    public void Slash()
    {
        animator.Play("Slash");
    }

    public float Attack(RoleType role, out Vector2 force)
    {
        force = new Vector2(10f * dir, 7f);
        return damage;
    }
    
    // 设置武器挥速度
    public void SetAttackSpeed(float factor)
    {
        animator.speed *= factor;
        // 偷懒平衡一下
        if (factor > 1f) damage += 5;
        else damage -= 5;
    }
}
