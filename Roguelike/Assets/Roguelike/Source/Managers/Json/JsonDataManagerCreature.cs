using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public partial class JsonDataManager
{
    private Dictionary<long, List<CreatureBaseStatInfoScript>> mCreatureBaseStatInfoScripts = new Dictionary<long, List<CreatureBaseStatInfoScript>>();
    private Dictionary<long, MonsterInfoScript> mMonsterInfoScripts = new Dictionary<long, MonsterInfoScript>();
    private Dictionary<long, PlayerInfoScript> mPlayerInfoScript = new Dictionary<long, PlayerInfoScript>();

    public UniTask LoadCreature()
    {
        mCreatureBaseStatInfoScripts.Clear();
        mMonsterInfoScripts.Clear();
        mPlayerInfoScript.Clear();

        mCreatureBaseStatInfoScripts = GetCreatureBaseStatInfoScriptList.GroupBy(g => g.creatureID)
                                                                        .ToDictionary(g => g.Key, v => v.ToList());

        mMonsterInfoScripts = GetMonsterInfoScriptList.ToDictionary(k => k.monsterID, v => v);

        mPlayerInfoScript = GetPlayerInfoScriptList.ToDictionary(k => k.playerID, v => v);

        return UniTask.CompletedTask;
    }
}
