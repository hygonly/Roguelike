using System.Collections.Generic;
using UnityEngine;

public abstract class SkillController : MonoBehaviour
{
    private Dictionary<int, SkillEffectHandler> mSkillEffectHandlers = new Dictionary<int, SkillEffectHandler>();
    private int mCurrentEffectIndex;

    public virtual void Init(Defines.SkillType _skillType, int _skillID)
    {
        
    }

    public void Execute()
    {
        if (mSkillEffectHandlers.TryGetValue(mCurrentEffectIndex, out var handler) == false)
            return;

        handler.Execute();
    }

    public virtual void Clear()
    {
        mSkillEffectHandlers.Clear();
    }
}
