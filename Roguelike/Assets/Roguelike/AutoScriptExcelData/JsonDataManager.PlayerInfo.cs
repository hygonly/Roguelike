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
public class PlayerInfoScript
{
	public long playerID { get; set; }
	public long basicSkillID { get; set; }
	public long skill1ID { get; set; }
	public long skill2ID { get; set; }

}

public partial class JsonDataManager
{
    private List<PlayerInfoScript> GetPlayerInfoScriptList { get { return listPlayerInfoScript; } }
    private List<PlayerInfoScript> listPlayerInfoScript;

    [Serializable]
    public class PlayerInfoScriptAll
    {
        public List<PlayerInfoScript> result;
    }

    public async UniTask LoadPlayerInfoScript()
    {
        var resultScript = new List<PlayerInfoScript>();

        try
        {
            var load = await Managers.Resource.LoadScript("creature", "playerInfo.json");
            if (string.IsNullOrEmpty(load) == true)
            {
                Debug.LogError("Failed load playerInfo.json Script");
                return;
            }

            JsonSerializerSettings settings = new JsonSerializerSettings();
            var json = JsonConvert.DeserializeObject<PlayerInfoScriptAll>("{ \"result\" : " + load + "}", settings);
            resultScript = json.result;
        }
        catch (Exception e)
        {
            Debug.LogError($"Load Failed: playerInfo.json Script\n {e.Message}");
        }
        
        listPlayerInfoScript = resultScript;
        Complete();
    }

    public void ClearPlayerInfoScript()
    {
        listPlayerInfoScript?.Clear();
    }
}