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
public class ActiveSkillScript
{
	public int skillID { get; set; }
	public Defines.ActiveSkillType skillType { get; set; }
	public string skillName { get; set; }
	public string skillDesc { get; set; }
	public string prefab { get; set; }
	public Defines.CooldownPolicy cooldownPolicy { get; set; }
	public float cooldown { get; set; }

}

public partial class JsonDataManager
{
    private List<ActiveSkillScript> GetActiveSkillScriptList { get { return listActiveSkillScript; } }
    private List<ActiveSkillScript> listActiveSkillScript;

    [Serializable]
    public class ActiveSkillScriptAll
    {
        public List<ActiveSkillScript> result;
    }

    public async UniTask LoadActiveSkillScript()
    {
        var resultScript = new List<ActiveSkillScript>();

        try
        {
            var load = await Managers.Resource.LoadScript("skill", "activeSkill.json");
            if (string.IsNullOrEmpty(load) == true)
            {
                Debug.LogError("Failed load activeSkill.json Script");
                return;
            }

            JsonSerializerSettings settings = new JsonSerializerSettings();
            var json = JsonConvert.DeserializeObject<ActiveSkillScriptAll>("{ \"result\" : " + load + "}", settings);
            resultScript = json.result;
        }
        catch (Exception e)
        {
            Debug.LogError($"Load Failed: activeSkill.json Script\n {e.Message}");
        }
        
        listActiveSkillScript = resultScript;
        Complete();
    }

    public void ClearActiveSkillScript()
    {
        listActiveSkillScript?.Clear();
    }
}