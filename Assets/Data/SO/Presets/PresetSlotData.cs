using System;

[Serializable]
public class PresetSlotData
{
    public string presetName;
    public string classId;
    public string raceId;
    public float hp;
    public float damage;
    public float attackSpeed;
    public bool IsEmpty => string.IsNullOrEmpty(classId);
}