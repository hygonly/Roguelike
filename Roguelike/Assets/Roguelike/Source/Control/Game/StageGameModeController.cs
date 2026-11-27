using UnityEngine;

public class StageGameModeController : MonoBehaviour
{


    public void Register()
    {
        Managers.Instance.RegistGameModeController(this);
    }
}
