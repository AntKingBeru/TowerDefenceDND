using UnityEngine;

[CreateAssetMenu(menuName = "TD/Abilities/Ranger/StartingCrit5")]
public class RangerStartingCritAbilitySO : AbilitySO, IPassiveAbility
{
    public float critChance = 0.05f;

    public override void Activate(TowerInstance user, GameObject target)
    {
        // Passive: no activation needed, handled on Apply
    }

    public override AbilityRuntime CreateRuntime()
    {
        return new AbilityRuntime(this) {cooldownRemaining = 0f};
    }
    
    // Called when ability applied
    public void ApplyPassive(TowerInstance user)
    {
        user.stats.critChance += critChance;
    }
}