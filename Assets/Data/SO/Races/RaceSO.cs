using UnityEngine;

[CreateAssetMenu(menuName = "TD/Race")]
public class RaceSO : ScriptableObject
{
    public string raceId;
    public string displayName;
    public AbilitySO racialAbility;

     public float hpModifier = 0f;
     public float damageModifier = 0f;
     public float attackSpeedModifier = 0f;

}