using UnityEngine;

public class StatCore
{
    protected StatData mBaseStats = new StatData();
    protected StatData mBuffStats = new StatData();
    protected StatData mDebuffStats = new StatData();

    public StatData BaseStats => mBaseStats;

    public void ClearBaseStats() => mBaseStats.Clear();

    public void IncreaseBaseStat(Defines.StatType statType, double statValue) => mBaseStats.IncreaseStat(statType, statValue);
    public void DecreaseBaseStat(Defines.StatType statType, double statValue) => mBaseStats.DecreaseStat(statType, statValue);
    public void SetBaseStat(Defines.StatType statType, double statValue) => mBaseStats.SetStat(statType, statValue);

    public void IncreaseBuffStat(Defines.StatType statType, double statValue) => mBuffStats.IncreaseStat(statType, statValue);
    public void DecreaseBuffStat(Defines.StatType statType, double statValue) => mBuffStats.DecreaseStat(statType, statValue);

    public void IncreaseDebuffStat(Defines.StatType statType, double statValue) => mDebuffStats.IncreaseStat(statType, statValue);
    public void DecreaseDebuffStat(Defines.StatType statType, double statValue) => mDebuffStats.DecreaseStat(statType, statValue);

    public double GetBaseStat(Defines.StatType statType) => mBaseStats.GetStat(statType);
    public double GetBuffStat(Defines.StatType statType) => mBuffStats.GetStat(statType);
    public double GetDebuffStat(Defines.StatType statType) => mDebuffStats.GetStat(statType);

    public double GetCalcStats(Defines.StatType statType)
    {
        double baseStatValue = GetBaseStat(statType);
        double buffStatValue = GetBuffStat(statType);
        double debuffStatValue = GetDebuffStat(statType);

        var calcStatValue = baseStatValue + buffStatValue - debuffStatValue;
        return calcStatValue;
    }
}
