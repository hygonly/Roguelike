using UnityEngine;

public abstract partial class SkillHandler : ISkillHandler
{
    public double CacluateDamage(CreatureControl _target)
    {
        var caculator = new DamageCaculator.Builder()
                                           .SetHandler(this)
                                           .Build();

        bool isBasicAttack = mEffectData.ActiveSkillType == Defines.ActiveSkillType.Basic;

        var caculateDamage = caculator.GetCaculateDamage(_target, isBasicAttack);
        return caculateDamage;
    }
}

public class DamageCaculator
{
    SkillHandler mSkillHandler;

    public double GetCaculateDamage(CreatureControl _target, bool _isBasicAttack)
    {
        var statData = _target.GetStatData();
        
        double caculateDamage = 0d;
        var attacker = mSkillHandler.Attacker.GetStatData();
        var effectData = mSkillHandler.GetEffectData;
        var skillValue = effectData.SkillValueFrom1000.From1000() * attacker.GetFinalStat(effectData.SkillValueFromStatType);

        if (_isBasicAttack == true)
        {
            caculateDamage = statData.GetCaculateBasicAttackDamage(attacker, skillValue);
        }
        else
        {
            caculateDamage = statData.GetCaculateSkillDamage(attacker, skillValue);
        }

        return caculateDamage;
    }

    public class Builder
    {
        DamageCaculator mCaculator = new DamageCaculator();

        public Builder SetHandler(SkillHandler _handler)
        {
            mCaculator.mSkillHandler = _handler;
            return this;
        }

        public DamageCaculator Build() => mCaculator;
    }
}