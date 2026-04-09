using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 敏捷 : Buff
{
    public override BuffType type => BuffType.敏捷;
    
    public override void OnApply()
    {
        // 速度提升 125%
        player.moveSpeed *= 1.25f;
    }

    public override void OnUpdate()
    {

    }

    public override void OnRemove()
    {
        // 恢复原速度
        player.moveSpeed /= 1.25f;
    }
}
