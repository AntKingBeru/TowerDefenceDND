using UnityEngine;

[CreateAssetMenu(menuName = "TD/TowerPreset")]
public class TowerPresetSO : ScriptableObject
{
    public string presetName;
    public TowerClassSO towerClass;
    public RaceSO race;
    public float hp;
    public float damage;
    public float attackSpeed;
}