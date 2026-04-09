using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 耐药性 : Buff
{
    public override BuffType type => BuffType.耐药性;
    
    public override void OnApply()
    {
        player.health += 80f;
        player.allowHeal = false;
    }

    public override void OnUpdate()
    {

    }

    public override void OnRemove()
    {
        player.allowHeal = true;
    }
}
