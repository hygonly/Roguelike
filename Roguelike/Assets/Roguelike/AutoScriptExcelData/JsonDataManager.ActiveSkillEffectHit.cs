/********************************************************/
/*Auto Create File*/
/*Source: ExcelToJson*/
/********************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

[Serializable]
public class ActiveSkillEffectHitScript
{
	public int effectID { get; set; }
	public Defines.EffectTypeHit effectType { get; set; }
	public long skillLevelValueFrom1000 { get; set; }
	public long skillValueFrom1000 { get; set; }

}

public partial class JsonDataManager
{
    private List<ActiveSkillEffectHitScript> GetActiveSkillEffectHitScriptList { get { return listActiveSkillEffectHitScript; } }
    private List<ActiveSkillEffectHitScript> listActiveSkillEffectHitScript;

    [Serializable]
    public class ActiveSkillEffectHitScriptAll
    {
        public List<ActiveSkillEffectHitScript> result;
    }

    public async UniTask LoadActiveSkillEffectHitScript()
    {
        var resultScript = new List<ActiveSkillEffectHitScript>();

        try
        {
            var load = await Managers.Resource.LoadScript("skill", "activeSkillEffectHit.json");
            if (string.IsNullOrEmpty(load) == true)
            {
                Debug.LogError("Failed load activeSkillEffectHit.json Script");
                return;
            }

            JsonSerializerSettings settings = new JsonSerializerSettings();
            var json = JsonConvert.DeserializeObject<ActiveSkillEffectHitScriptAll>("{ \"result\" : " + load + "}", settings);
            resultScript = json.result;
        }
        catch (Exception e)
        {
            Debug.LogError($"Load Failed: activeSkillEffectHit.json Script\n {e.Message}");
        }
        
        listActiveSkillEffectHitScript = resultScript;
        Complete();
    }

    public void ClearActiveSkillEffectHitScript()
    {
        listActiveSkillEffectHitScript?.Clear();
    }
}