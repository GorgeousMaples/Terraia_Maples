using UnityEngine;

/**
 * 敌人抽象类
 */
public abstract class Enemy : MonoBehaviour
{
    // 身份
    protected RoleType role = RoleType.怪物;
    // 玩家信息
    protected Player player => GameManager.instance.player;
    
    // 最大血量
    protected abstract float maxHealth { get; }
    
    // 生命值
    private float _health = 50f;
    protected float health
    {
        get => _health;
        set => _health = Mathf.Clamp(value, 0f, maxHealth);
    }

    public abstract void Init();
}