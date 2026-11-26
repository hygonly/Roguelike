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
public class SkillConditionScript
{
	public int effectID { get; set; }
	public Defines.SkillConditionType conditionType { get; set; }
	public long conditionSubType { get; set; }
	public long conditionValue { get; set; }

}

public partial class JsonDataManager
{
    private List<SkillConditionScript> GetSkillConditionScriptList { get { return listSkillConditionScript; } }
    private List<SkillConditionScript> listSkillConditionScript;

    [Serializable]
    public class SkillConditionScriptAll
    {
        public List<SkillConditionScript> result;
    }

    public async UniTask LoadSkillConditionScript()
    {
        var resultScript = new List<SkillConditionScript>();

        try
        {
            var load = await Managers.Resource.LoadScript("skill", "skillCondition.json");
            if (string.IsNullOrEmpty(load) == true)
            {
                Debug.LogError("Failed load skillCondition.json Script");
                return;
            }

            JsonSerializerSettings settings = new JsonSerializerSettings();
            var json = JsonConvert.DeserializeObject<SkillConditionScriptAll>("{ \"result\" : " + load + "}", settings);
            resultScript = json.result;
        }
        catch (Exception e)
        {
            Debug.LogError($"Load Failed: skillCondition.json Script\n {e.Message}");
        }
        
        listSkillConditionScript = resultScript;
        Complete();
    }

    public void ClearSkillConditionScript()
    {
        listSkillConditionScript?.Clear();
    }
}