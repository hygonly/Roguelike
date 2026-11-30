using UnityEngine;

public class CreatureStatData : StatCore
{
    public long MaxHp => mMaxHp;
    private long mMaxHp;

    public long Hp => mHp;
    private long mHp;

    public double FinalAttack => mFinalAttack;
    public double FinalDefence => mFinalDefence;
    public double BasicAttack => mBasicAttack;
    public double BasicDefence => mBasicDefence;

    public double mFinalAttack;
    public double mFinalDefence;
    public double mBasicAttack;
    public double mBasicDefence;

    public void SetHp(long _currentHp)
    {
        var maxHp = GetCalcHp();
        if (_currentHp >= maxHp)
            _currentHp = maxHp;

        mHp = _currentHp;
    }

    public void SetMaxHp(long _maxHp)
    {
        mHp = _maxHp;
        mMaxHp = _maxHp;
    }

    public void ResetHp(long _hp)
    {
        mHp = _hp;
        mMaxHp = _hp;
    }

    public void RefreshStat(bool _initialize)
    {
        var calcHp = GetCalcHp();
        if (_initialize)
        {
            ResetHp(calcHp);
        }
        else
        {
            SetMaxHp(calcHp);
        }

        SetFinalAttack(GetFinalAttack());
        SetFinalDefence(GetFinalDefense());
        SetBasicAttack(GetBasicAttack());
        SetBasicDefence(GetBasicDefense());

    }

    public double GetFinalStat(Defines.StatType _statType)
    {
        switch (_statType)
        {
            case Defines.StatType.BaseHp:
                return GetCalcHp();
            case Defines.StatType.BaseAttack:
                return GetFinalAttack();
            case Defines.StatType.BaseDefense:
                return GetFinalDefense();
            default:
                return GetCalcStats(_statType);
        }
    }

    public void SetFinalAttack(double _statValue) => mFinalAttack = _statValue;
    public void SetFinalDefence(double _statValue) => mFinalDefence = _statValue;
    public void SetBasicAttack(double _statValue) => mBasicAttack = _statValue;
    public void SetBasicDefence(double _statValue) => mBasicDefence = _statValue;

    public double GetFinalAttack()
    {
        var caculateStat = GetCalcStats(Defines.StatType.BaseAttack);
        var bonusStat = GetBonusAttackDamage();
        return caculateStat * bonusStat;
    }

    public double GetFinalDefense()
    {
        var caculateStat = GetCalcStats(Defines.StatType.BaseDefense);
        var bonusStat = GetBonusDefense();
        return caculateStat * bonusStat;
    }

    public long GetCalcHp()
    {
        var caculateStat = GetCalcStats(Defines.StatType.BaseHp);
        var bonusStat = GetBonusMaxHp();
        double result = caculateStat * bonusStat;
        return (long) result;
    }


    public double GetBasicAttack()
    {
        var attack = GetCalcStats(Defines.StatType.BaseAttack);
        return attack;
    }
    
    public double GetBasicDefense() 
    {
        var attack = GetCalcStats(Defines.StatType.BaseDefense);
        return attack;
    }

    public double GetBasicMaxHP()
    {
        var attack = GetCalcStats(Defines.StatType.BaseHp);
        return attack;
    }

    public double GetCaculateSkillDamage(CreatureStatData _attacker, double _damage)
    {
        var defense = GetFinalDefense();
        var caclc = _damage - defense;
        return caclc;
    }

    public double GetCaculateBasicAttackDamage(CreatureStatData _attacker, double _damage)
    {
        var defense = GetFinalDefense();
        var caclc = _damage - defense;
        return caclc;
    }

    public double GetBonusAttackDamage()
    {
        var increaseStat = GetCalcStats(Defines.StatType.IncreaseAttack);
        double result = (1d + increaseStat);
        return result;
    }

    public double GetBonusDefense()
    {
        var increaseStat = GetCalcStats(Defines.StatType.IncreaseDefense);
        double result = (1d + increaseStat);
        return result;
    }

    public double GetBonusMaxHp()
    {
        var increaseStat = GetCalcStats(Defines.StatType.IncreaseMaxHp);
        double result = (1d + increaseStat);
        return result;
    }
}
