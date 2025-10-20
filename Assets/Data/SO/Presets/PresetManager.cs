using System.IO;
using UnityEngine;

public class PresetManager : MonoBehaviour
{
    public PresetSaveData data;
    private string savePath;

    private void Awake()
    {
        savePath = Path.Combine(Application.persistentDataPath, "tower_presets.json");
        Load();
    }

    public void Load()
    {
        if (File.Exists(savePath))
        {
            var json = File.ReadAllText(savePath);
            data = JsonUtility.FromJson<PresetSaveData>(json);
        }
        else
        {
            data = new PresetSaveData();
            // Initialize slots as empty
            for (var i = 0; i < data.slots.Length; i++)
            {
                data.slots[i] = new PresetSlotData();
            }

            Save();
        }
    }

    public void Save()
    {
        var json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    public void SetSlot(int index, PresetSlotData slot)
    {
        data.slots[index] = slot;
        Save();
    }
    
    public PresetSlotData GetSlot(int index) => data.slots[index];
}