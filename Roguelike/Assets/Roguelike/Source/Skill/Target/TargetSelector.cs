using System.Collections.Generic;
using UnityEngine;
using HYG.Physics;
using Bounds = HYG.Physics.Bounds;

public class TargetSelector
{
    private TargetPolicyRuntimeData mData;

    public HashSet<CreatureControl> GetSelectTargets(HashSet<CreatureControl> _creatures)
    {
        var result = new HashSet<CreatureControl>();
        var candiates = mData.GetTargetCandidates(_creatures);

        switch (mData.TargetPolicy)
        {
            case Defines.TargetPolicy.Monster:
                return GetTargetsByEnemy(candiates, mData.AttackRange);
            case Defines.TargetPolicy.Me:
                result.Add(mData.Owner);
                break;
            case Defines.TargetPolicy.All:
                break;
        }

        return result;
    }

    private HashSet<CreatureControl> GetTargetsByEnemy(HashSet<CreatureControl> _targetCandidates, in Bounds _attackBounds)
    {
        var result = new HashSet<CreatureControl>();
        foreach (var target in _targetCandidates)
        {
            if (PhysicsQuery.Overlap(_attackBounds, target.Bounds) == true)
                result.Add(target);
        }

        return result;
    }



    public class Builder
    {
        TargetSelector mSelector = new TargetSelector();

        public Builder SetRuntimeData(in TargetPolicyRuntimeData _data)
        {
            mSelector.mData = _data;
            return this;
        }

        public TargetSelector Build()
        {
            return mSelector;
        }
    }
}
