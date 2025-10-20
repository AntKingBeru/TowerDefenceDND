using UnityEngine;

[CreateAssetMenu(menuName = "TD/Abilities/Ranger/Option_Crit5")]
public class RangerOptionCrit5 : AbilitySO, IPassiveAbility
{
    public override void Activate(TowerInstance user, GameObject target) { }
    public void ApplyPassive(TowerInstance user) => user.stats.critChance += 0.05f;
}