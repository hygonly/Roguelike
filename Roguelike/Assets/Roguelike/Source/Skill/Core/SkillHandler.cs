using System;
using System.Collections.Generic;
using UnityEngine;

public interface ISkillHandler
{
    void OnEnter();
    bool OnUpdate();
    void OnExit();
}

public abstract partial class SkillHandler : ISkillHandler
{
    public CreatureControl Attacker => mAttacker;
    public HashSet<CreatureControl> GetAppliedTargets => mAppliedTargets;

    protected CreatureControl mAttacker;
    protected HashSet<CreatureControl> mAppliedTargets = new HashSet<CreatureControl>();
    
    protected EffectData mEffectData;
    protected EffectActionTimer mPredelayTimer = new EffectActionTimer();

    protected Defines.EffectActionState mEffectActionState;
    protected bool mAppliedEffect;

    public EffectData GetEffectData => mEffectData;

    public virtual void Reset()
    {
        mEffectActionState = Defines.EffectActionState.None;
        mAppliedEffect = false;
    }

    public void Execute()
    {
        ProgressSkillState();
    }

    protected void ProgressSkillState()
    {
        if (mEffectActionState == Defines.EffectActionState.Enter)
        {
            OnEnter();
            TransitionToNextState();
        }

        if (mEffectActionState == Defines.EffectActionState.Update)
        {
            OnUpdate();
        }

        if (mEffectActionState == Defines.EffectActionState.Exit)
        {
            OnExit();
            TransitionToNextState();
        }
    }

    public virtual void OnEnter()
    {
        OnAssignedEffectData();
        SetActionDelayTimer(mEffectData.PreDelayPerMilliSeconds);
    }

    public virtual void OnExit()
    {
        try
        {
            Revert();
        }
        finally
        {
            mAppliedTargets.Clear();
        }
    }

    public virtual bool OnUpdate()
    {
        return UpdatePreDelayTimer();
    }

    public void SetActionDelayTimer(int _predelayTickCount) => mPredelayTimer.InitTickCount(_predelayTickCount);

    public bool IsFinished() => mEffectActionState == Defines.EffectActionState.Finish;
    public bool UpdatePreDelayTimer() => mPredelayTimer.ShouldProgressTick(); 

    protected void TransitionToNextState() => ++mEffectActionState;

    protected virtual void OnAssignedEffectData() { }

    protected virtual void Apply()
    {
        mAppliedEffect = TryApply();
    }

    protected abstract bool TryApply();
    protected abstract void Revert();
}
