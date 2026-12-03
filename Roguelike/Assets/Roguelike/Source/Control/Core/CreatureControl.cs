using Sirenix.OdinInspector;
using Bounds = HYG.Physics.Bounds;

public abstract partial class CreatureControl : SerializedMonoBehaviour
{
    public long CreatureID;
    public Bounds Bounds => mBounds;
    public Defines.CreatureType CreatureType => mCreatureType;
    public CreatureStatData GetStatData() => mStatData;
    
    protected Bounds mBounds;
    protected Defines.CreatureState mState;
    protected Defines.CreatureType mCreatureType;

    protected CreatureStatData mStatData;

    protected virtual void Start()
    {
        Init();
        OnChangeSubscribes();
    }

    protected abstract void Init();
    protected abstract void OnChangeSubscribes();

    protected virtual void FixedUpdate()
    {
        switch (mState)
        {
            case Defines.CreatureState.Dead:
                UpdateDead();
                break;
            case Defines.CreatureState.Idle:
                UpdateIdle();
                break;
            case Defines.CreatureState.Move:
                UpdateMove();
                break;
            case Defines.CreatureState.Skill:
                UpdateSkill();
                break;
            case Defines.CreatureState.Defense:
                UpdateDefense();
                break;
            case Defines.CreatureState.Hit:
                UpdateHit();
                break;
        }

        mBounds.SetCurrentPosition(transform.position);
    }

    protected virtual void UpdateIdle() { }
    protected virtual void UpdateMove() { }
    protected virtual void UpdateSkill() { }
    protected virtual void UpdateDefense() { }
    protected virtual void UpdateHit() { }
    protected virtual void UpdateDead() { }

    protected abstract void ChangeState(Defines.CreatureState _creatureState);

    public virtual bool TryApplyHitEffect(SkillHandler _skillHandler)
    {
        if (IsInvulnerable() == true)
            return false;

        double damage = _skillHandler.CacluateDamage(this);
        SubtractHp(damage);
        return true;
    }

    public bool IsInvulnerable()
    {
        return false;
    }

    public virtual void SubtractHp(double _finalDamage)
    {

    }

    public void SetCurrentHP(long _hp) => mStatData.SetHp(_hp);
}
