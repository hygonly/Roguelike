using UnityEngine;

public class EffectActionTimer
{
    public int CurrentTick => mTickCount;
    public int TargetTickCount => mTickCount;

    private int mTickCount = 0;
    private int mTargetTickCount = 0;

    public void Reset()
    {
        mTickCount = 0;
        mTargetTickCount = 0;
    }

    public void InitTickCount(int _targetTick)
    {
        mTickCount = 0;
        mTargetTickCount = _targetTick;
    }

    public bool ShouldProgressTick() => EvaluteProgressTick();

    private bool EvaluteProgressTick()
    {
        var interval = Config.GetUpdateTickGameInterval();
        mTickCount += interval;
        return mTickCount >= mTargetTickCount;
    }

    public float GetProgressTick()
    {
        if (mTargetTickCount == 0)
            return 1f;

        return Mathf.Clamp01((float) mTickCount / mTargetTickCount);
    }
}
