using System.Linq;
using UnityEngine;

public enum TowerType
{
    Melee,
    Ranged,
    Support,
    Debuff
}

[CreateAssetMenu(menuName = "TD/TowerClass")]
public class TowerClassSO : ScriptableObject
{
    public string classId;
    public string displayName;
    public TowerType towerType;
    
    public AbilityChoice[] breakpointChoices;
    
    [Header("Base Stats")]
    public float baseHp = 100f;
    public float baseDamage = 10f;
    public float baseAttackSpeed = 1f;
    public float baseRange = 3f;
    
    [Header("Abilities")]
    public AbilitySO startingAbility;
    public AbilitySO[] level3Options = new AbilitySO[2];
    public AbilitySO[] level6Options = new AbilitySO[2];
    public AbilitySO[] level9Options = new AbilitySO[2];
    public AbilitySO[] level12Options = new AbilitySO[2];
    
    public AbilityChoice GetAbilityChoiceForLevel(int level)
    {
        return breakpointChoices.FirstOrDefault(choice => choice.level == level);
    }
}