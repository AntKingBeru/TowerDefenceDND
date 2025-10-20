using UnityEngine;

public class TowerFactory : MonoBehaviour
{
    public GameObject towerPrefab; // Generic TowerInstance prefab

    public TowerInstance CreateFromPreset(PresetSlotData slotData, TowerClassSO classSo, RaceSO raceSo,
        Vector3 position)
    {
        var go = Instantiate(towerPrefab, position, Quaternion.identity);
        var instance = go.GetComponent<TowerInstance>();
        instance.ConfigureFromPreset(slotData, classSo, raceSo);
        return instance;
    }
}