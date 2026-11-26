using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class JsonDataManager
{
    private Dictionary<int, ActiveSkillScript> mActiveSkillScripts = new Dictionary<int, ActiveSkillScript>();
    private Dictionary<int, List<ActiveSkillEffectScript>> mActiveSkillEffectScripts = new Dictionary<int, List<ActiveSkillEffectScript>>();
    private Dictionary<int, List<SkillConditionScript>> mSkillConditionScripts = new Dictionary<int, List<SkillConditionScript>>();
    private Dictionary<int, SkillTargetPolicyScript> mSkillTargetPolicyScripts = new Dictionary<int, SkillTargetPolicyScript>();

    public UniTask LoadSkill()
    {
        mActiveSkillScripts.Clear();
        mActiveSkillEffectScripts.Clear();
        mSkillConditionScripts.Clear();
        mSkillTargetPolicyScripts.Clear();

        mActiveSkillScripts = GetActiveSkillScriptList.ToDictionary(k => k.skillID, v => v);

        mActiveSkillEffectScripts = GetActiveSkillEffectScriptList.GroupBy(g => g.skillID)
                                                                      .ToDictionary(k => k.Key, v => v.ToList());

        mSkillConditionScripts = GetSkillConditionScriptList.GroupBy(g => g.effectID)
                                                                    .ToDictionary(k => k.Key, v => v.ToList());

        mSkillTargetPolicyScripts = GetSkillTargetPolicyScriptList.ToDictionary(k => k.effectID, v => v);

        return UniTask.CompletedTask;
    }
}
