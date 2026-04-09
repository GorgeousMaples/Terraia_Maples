using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 铁皮 : Buff
{
    public override BuffType type => BuffType.铁皮;
    
    public override void OnApply()
    {
        // 防御值 + 6
        player.defense += 6;
    }

    public override void OnUpdate()
    {

    }

    public override void OnRemove()
    {
        player.defense -= 6;
    }
}
