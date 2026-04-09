using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 荆棘 : Buff
{
    public override BuffType type => BuffType.荆棘;
    
    public override void OnApply()
    {
        player.isThorn = true;
    }

    public override void OnUpdate()
    {

    }

    public override void OnRemove()
    {
        player.isThorn = false;
    }
}
