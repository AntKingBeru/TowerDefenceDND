using UnityEngine;

[CreateAssetMenu(menuName = "TD/Abilities/Ranger/Option_Crit10")]
public class RangerOptionCrit10 : AbilitySO, IPassiveAbility
{
    public override void Activate(TowerInstance user, GameObject target) { }
    public void ApplyPassive(TowerInstance user) => user.stats.critChance += 0.1f;
}