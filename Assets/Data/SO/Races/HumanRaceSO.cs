using UnityEngine;

[CreateAssetMenu(menuName = "TD/Races/Human")]
public class HumanRaceSO : RaceSO
{
    private void OnValidate()
    {
        raceId = "human";
        displayName = "Human";
        racialAbility = null;
        hpModifier = 0f;
        damageModifier = 0f;
        attackSpeedModifier = 0f;
    }
}
