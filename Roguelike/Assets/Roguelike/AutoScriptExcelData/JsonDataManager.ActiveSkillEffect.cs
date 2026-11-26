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
public class ActiveSkillEffectScript
{
	public int skillID { get; set; }
	public int effectID { get; set; }
	public int index { get; set; }
	public Defines.EffectType effectType { get; set; }
	public float delay { get; set; }

}

public partial class JsonDataManager
{
    private List<ActiveSkillEffectScript> GetActiveSkillEffectScriptList { get { return listActiveSkillEffectScript; } }
    private List<ActiveSkillEffectScript> listActiveSkillEffectScript;

    [Serializable]
    public class ActiveSkillEffectScriptAll
    {
        public List<ActiveSkillEffectScript> result;
    }

    public async UniTask LoadActiveSkillEffectScript()
    {
        var resultScript = new List<ActiveSkillEffectScript>();

        try
        {
            var load = await Managers.Resource.LoadScript("skill", "activeSkillEffect.json");
            if (string.IsNullOrEmpty(load) == true)
            {
                Debug.LogError("Failed load activeSkillEffect.json Script");
                return;
            }

            JsonSerializerSettings settings = new JsonSerializerSettings();
            var json = JsonConvert.DeserializeObject<ActiveSkillEffectScriptAll>("{ \"result\" : " + load + "}", settings);
            resultScript = json.result;
        }
        catch (Exception e)
        {
            Debug.LogError($"Load Failed: activeSkillEffect.json Script\n {e.Message}");
        }
        
        listActiveSkillEffectScript = resultScript;
        Complete();
    }

    public void ClearActiveSkillEffectScript()
    {
        listActiveSkillEffectScript?.Clear();
    }
}