using UnityEngine;

/**
 * 攻击者接口
 * 它的实现类不仅仅是怪物类、也有可能是子弹类等表示可以造成伤害的物体
 */
public interface IAttacker
{
    // 攻击方法，根据攻击对象的不同，返回基础伤害
    float Attack(RoleType role, out Vector2 force);
    
    // 攻击者的类型
    RoleType role { get; }
}