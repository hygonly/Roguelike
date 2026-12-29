using System.Collections.Generic;
using UnityEngine;

public class EffectData
{
    EffectRuntimeData mData;

    public Defines.SkillType SkillType => mData.SkillType;
    public Defines.ActiveSkillType ActiveSkillType => mData.ActiveSkillType;
    public int SkillID => mData.SkillID;
    public Defines.EffectType EffectType => mData.EffectType;
    public int EffectID => mData.EffectID;
    public string PreEffectPrefabName => mData.PreEffectPrefabName;
    public string EffectPrefabName => mData.EffectPrefabName;
    public Defines.CooldownPolicy CooldownPolicy => mData.CooldownPolicy;
    public float CooldownCost => mData.CooldownCost;
    public float CurrentCooldown => mData.CurrentCooldown;
    public int PreDelayPerMilliSeconds => mData.PreDelayPerMilliSeconds;
    public Defines.StatType SkillValueFromStatType => mData.SkillValueFromStatType;
    public long SkillLevelValueFrom1000 => mData.SkillLevelValueFrom1000;
    public long SkillValueFrom1000 => mData.SkillValueFrom1000;

    public TargetPolicyRuntimeData GetTargetPolicyData() => mTargetPolicyRuntimeData;
    protected TargetPolicyRuntimeData mTargetPolicyRuntimeData;

    public class Builder<T> where T : EffectData, new()
    {
        protected T mData = new T();

        public Builder<T> SetData(in EffectRuntimeData _data)
        {
            mData.mData = _data;
            return this;
        }

        public T Build()
        {
            return mData;
        }
    }
}

public struct EffectRuntimeData
{
    public Defines.SkillType SkillType;
    public Defines.ActiveSkillType ActiveSkillType;
    public int SkillID;
    public Defines.EffectType EffectType;
    public int EffectID;
    public Defines.CooldownPolicy CooldownPolicy;
    public float CooldownCost;
    public float CurrentCooldown;
    public string PreEffectPrefabName;
    public string EffectPrefabName;
    public int PreDelayPerMilliSeconds;
    public Defines.StatType SkillValueFromStatType;
    public long SkillLevelValueFrom1000;
    public long SkillValueFrom1000;
}

public class TargetPolicyRuntimeData
{
    public CreatureControl Owner => mOwner;
    public Defines.TargetPolicy TargetPolicy => mTargetPolicy;
    public int TargetCount => mTargetCount;
    
    private CreatureControl mOwner;
    private Defines.TargetPolicy mTargetPolicy;
    private int mTargetCount;
    
    public HashSet<CreatureControl> GetTargetCandidates(HashSet<CreatureControl> _creatures)
    {
        if (mTargetPolicy == Defines.TargetPolicy.None)
        {
            Debug.LogError($"Not setting Target Policy {mTargetPolicy}");
            return new HashSet<CreatureControl>();
        }

        if (mTargetPolicy == Defines.TargetPolicy.Me)
            return new HashSet<CreatureControl>() { mOwner };

        var candidates = new HashSet<CreatureControl>();
        foreach (var creature in _creatures)
        {
            if (mTargetPolicy == Defines.TargetPolicy.Monster)
            {
                if (creature.CreatureType == Defines.CreatureType.Monster)
                {
                    candidates.Add(creature);
                }
            }
            else
            {
                candidates.Add(creature);
            }
        }

        return candidates;
    }

    public class Builder
    {
        private TargetPolicyRuntimeData mData = new TargetPolicyRuntimeData();

        public Builder SetTargetPolicy(SkillTargetPolicyScript _script)
        {
            mData.mTargetPolicy = _script.targetPolicy;
            mData.mTargetCount = _script.targetCount;
            return this;
        }

        public TargetPolicyRuntimeData Build()
        {
            return mData;
        }
    }
}
