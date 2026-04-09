using UnityEngine;

public class 猛爪手套 : AccessoryEffect
{
    [SerializeField] private float factor = 3f;
    
    public override void OnApply()
    {
        // 挥速提高 120%
        player.weapon.SetAttackSpeed(factor);
    }

    public override void OnRemove()
    {
        // 恢复原挥速
        player.weapon.SetAttackSpeed(1 / factor);
    }
}