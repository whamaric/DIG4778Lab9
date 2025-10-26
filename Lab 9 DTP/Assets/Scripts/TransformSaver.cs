using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using System.Linq;

public class TransformSaver : MonoBehaviour
{
    public string saveFileName = "positions.json";
    private List<ISaveable> saveables = new List<ISaveable>();

    public GameObject[] targetPrefabs; // Assign both prefabs in the Inspector

    public void Register(ISaveable saveable)
    {
        if (!saveables.Contains(saveable))
            saveables.Add(saveable);
    }

    public void Unregister(ISaveable saveable)
    {
        saveables.Remove(saveable);
    }

    public void SavePositions()
    {
        var states = new List<object>();
        foreach (var saveable in saveables)
        {
            states.Add(saveable.CaptureState());
        }
        string json = JsonConvert.SerializeObject(states, Formatting.Indented);
        File.WriteAllText(Path.Combine(Application.persistentDataPath, saveFileName), json);
    }

    public void LoadPositions()
    {
        string path = Path.Combine(Application.persistentDataPath, saveFileName);
        if (!File.Exists(path)) return;

        string json = File.ReadAllText(path);
        var rawStates = JsonConvert.DeserializeObject<List<Newtonsoft.Json.Linq.JObject>>(json);

        // Collect saved target IDs and states
        var savedStates = new Dictionary<string, Newtonsoft.Json.Linq.JObject>();
        foreach (var state in rawStates)
        {
            if (state["id"] != null)
            {
                savedStates[state["id"].ToString()] = state;
            }
        }
        var savedIds = new HashSet<string>(savedStates.Keys);

        // Get all current targets in the scene
        var allTargets = GameObject.FindGameObjectsWithTag("Target")
            .Select(go => go.GetComponent<Target>())
            .Where(t => t != null)
            .ToList();

        // Destroy targets that are not in the saved list and remove from saveables
        foreach (var target in allTargets)
        {
            if (!savedIds.Contains(target.UniqueId))
            {
                saveables.Remove(target);
                Destroy(target.gameObject);
            }
        }

        // Restore state for targets that exist and match by ID
        foreach (var target in allTargets)
        {
            if (savedStates.TryGetValue(target.UniqueId, out var state))
            {
                target.RestoreState(state);
            }
        }

        // Respawn missing targets
        foreach (var kvp in savedStates)
        {
            string id = kvp.Key;
            var state = kvp.Value;
            bool exists = allTargets.Any(t => t.UniqueId == id);
            if (!exists && targetPrefabs != null && targetPrefabs.Length > 0)
            {
                int prefabType = state["prefabType"] != null ? state["prefabType"].ToObject<int>() : 0;
                if (prefabType >= 0 && prefabType < targetPrefabs.Length)
                {
                    GameObject newTarget = Instantiate(targetPrefabs[prefabType]);
                    var targetComp = newTarget.GetComponent<Target>();
                    if (targetComp != null)
                    {
                        targetComp.RestoreState(state);
                        Register(targetComp); // Register after restoring state
                    }
                }
            }
        }
    }
}
