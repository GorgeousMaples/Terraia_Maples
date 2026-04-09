using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 恢复 : Buff
{
    public override BuffType type => BuffType.恢复;
    private Clock clock = new(5, true);
    
    public override void OnApply()
    {

    }

    public override void OnUpdate()
    {
        if (clock.IsReady())
        {
            player.health += 10f;
            clock.Reset();
        }
        else
        {
            clock.Tick();
        }
    }

    public override void OnRemove()
    {

    }
}
