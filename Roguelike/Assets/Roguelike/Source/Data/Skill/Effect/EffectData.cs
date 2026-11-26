using UnityEngine;

public class EffectData
{
    protected Defines.SkillType mSkillType;
    protected int mSkillID;
    
    protected Defines.EffectType mEffectType;
    protected int mEffectID;

    protected string mPreEffectPrefabName;
    protected string mEffectPrefabName;

    protected Defines.CooldownPolicy mCooldownPolicy;
    protected float mCooldownCost;
    protected float CurrentCooldown;
}

public struct EffectRuntimeData
{
    public Defines.SkillType SkillType;
    public int SkillID;
    
    public Defines.EffectType EffectType;
    public int EffectID;
    

    public Defines.CooldownPolicy CooldownPolicy;
    public float CooldownCost;
    public float CurrentCooldown;
    
    public string PreEffectPrefabName;
    public string EffectPrefabName;

}
