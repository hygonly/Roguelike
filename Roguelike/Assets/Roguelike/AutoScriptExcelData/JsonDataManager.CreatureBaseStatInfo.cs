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
public class CreatureBaseStatInfoScript
{
	public long creatureID { get; set; }
	public Defines.StatType statType { get; set; }
	public Int64 statValue10000 { get; set; }

}

public partial class JsonDataManager
{
    private List<CreatureBaseStatInfoScript> GetCreatureBaseStatInfoScriptList { get { return listCreatureBaseStatInfoScript; } }
    private List<CreatureBaseStatInfoScript> listCreatureBaseStatInfoScript;

    [Serializable]
    public class CreatureBaseStatInfoScriptAll
    {
        public List<CreatureBaseStatInfoScript> result;
    }

    public async UniTask LoadCreatureBaseStatInfoScript()
    {
        var resultScript = new List<CreatureBaseStatInfoScript>();

        try
        {
            var load = await Managers.Resource.LoadScript("creature", "creatureBaseStatInfo.json");
            if (string.IsNullOrEmpty(load) == true)
            {
                Debug.LogError("Failed load creatureBaseStatInfo.json Script");
                return;
            }

            JsonSerializerSettings settings = new JsonSerializerSettings();
            var json = JsonConvert.DeserializeObject<CreatureBaseStatInfoScriptAll>("{ \"result\" : " + load + "}", settings);
            resultScript = json.result;
        }
        catch (Exception e)
        {
            Debug.LogError($"Load Failed: creatureBaseStatInfo.json Script\n {e.Message}");
        }
        
        listCreatureBaseStatInfoScript = resultScript;
        Complete();
    }

    public void ClearCreatureBaseStatInfoScript()
    {
        listCreatureBaseStatInfoScript?.Clear();
    }
}