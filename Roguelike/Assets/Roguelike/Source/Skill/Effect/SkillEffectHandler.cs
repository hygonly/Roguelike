using UnityEngine;

public class SkillEffectHandler : MonoBehaviour
{
    private SkillHandler mSkillHandler;

    public void Execute() => mSkillHandler.Execute();
    public bool IsFinished() => mSkillHandler.IsFinished();

    private void OnTriggerEnter2D(Collider2D collision)
    {
            
    }
}
