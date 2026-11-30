using System.Collections.Generic;
using UnityEngine;

public class StatData
{
    public Dictionary<Defines.StatType, double> StatDatas { get; private set; } = new Dictionary<Defines.StatType, double>();

    public void Clear()
    {
        StatDatas.Clear();
    }

    public double IncreaseStat(Defines.StatType _statType, double _value)
    {
        if (_statType == Defines.StatType.None)
            return -0d;

        if (StatDatas.TryGetValue(_statType, out var currentValue) == false)
            currentValue = 0d;

        var value = currentValue + _value;
        StatDatas[_statType] = value;
        return value;
    }

    public double DecreaseStat(Defines.StatType _statType, double _value)
    {
        if (_statType == Defines.StatType.None)
            return -0d;

        if (StatDatas.TryGetValue(_statType, out var currentValue) == true)
        {
            _value = currentValue - _value;
        }
        else
        {
            _value *= -1;
        }

        StatDatas[_statType] = _value;
        return _value;
    }

    public double SetStat(Defines.StatType _statType, double _statValue)
    {
        if (_statType == Defines.StatType.None)
            return 0d;

        StatDatas[_statType] = _statValue;
        return _statValue;
    }

    public double SetStatFrom10000(Defines.StatType _statType, long _statValue)
    {
        if (_statType == Defines.StatType.None)
            return 0d;

        var value = (double)_statValue * 0.0001d;
        StatDatas[_statType] = value;
        return value;
    }

    public double GetStat(Defines.StatType _statType) => StatDatas.GetValueOrDefault(_statType);
}
