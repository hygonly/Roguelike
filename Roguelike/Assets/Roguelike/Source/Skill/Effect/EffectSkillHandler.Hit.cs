using UnityEngine;

public class USE_HIT : SkillHandler
{
    protected override bool TryApply()
    {
        Apply();
        return true;
    }

    public override bool OnUpdate()
    {
        if (base.OnUpdate() == false)
            return false;

        TryApply();
        TransitionToNextState();
        return true;
    }

    protected override void Apply()
    {
        foreach (var target in mAppliedTargets)
            target.TryApplyHitEffect(this);
    }

    protected override void Revert()
    {

    }

}