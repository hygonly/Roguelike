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
public class SkillTargetPolicyScript
{
	public int effectID { get; set; }
	public Defines.TargetPolicy targetPolicy { get; set; }
	public int targetCount { get; set; }

}

public partial class JsonDataManager
{
    private List<SkillTargetPolicyScript> GetSkillTargetPolicyScriptList { get { return listSkillTargetPolicyScript; } }
    private List<SkillTargetPolicyScript> listSkillTargetPolicyScript;

    [Serializable]
    public class SkillTargetPolicyScriptAll
    {
        public List<SkillTargetPolicyScript> result;
    }

    public async UniTask LoadSkillTargetPolicyScript()
    {
        var resultScript = new List<SkillTargetPolicyScript>();

        try
        {
            var load = await Managers.Resource.LoadScript("skill", "skillTargetPolicy.json");
            if (string.IsNullOrEmpty(load) == true)
            {
                Debug.LogError("Failed load skillTargetPolicy.json Script");
                return;
            }

            JsonSerializerSettings settings = new JsonSerializerSettings();
            var json = JsonConvert.DeserializeObject<SkillTargetPolicyScriptAll>("{ \"result\" : " + load + "}", settings);
            resultScript = json.result;
        }
        catch (Exception e)
        {
            Debug.LogError($"Load Failed: skillTargetPolicy.json Script\n {e.Message}");
        }
        
        listSkillTargetPolicyScript = resultScript;
        Complete();
    }

    public void ClearSkillTargetPolicyScript()
    {
        listSkillTargetPolicyScript?.Clear();
    }
}