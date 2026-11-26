using System.Collections.Generic;
using UnityEngine;

public abstract class SkillController : MonoBehaviour
{
    private List<SkillHandler> mSkillHandlers = new List<SkillHandler>();
    private bool mInit = false;

    public virtual bool Init(Defines.SkillType _skillType, int _skillID)
    {
        if (mInit == true)
            return false;

        mSkillHandlers = _skillType.CreateSkillHandlers(_skillID);
        mInit = true;
        return true;
    }

    public void Execute()
    {
        if (mInit == true)
            return;

        ProgressSkill();
    }

    public void ProgressSkill()
    {
        foreach (var handler in mSkillHandlers)
            handler.Execute();
    }

    public virtual void Clear()
    {
        mSkillHandlers.Clear();
        mInit = false;
    }
}
