public class 幸运马掌 : AccessoryEffect
{
    public override void OnApply()
    {
        player.isIgnoreFall = true;
    }

    public override void OnRemove()
    {
        player.isIgnoreFall = false;
    }
}