using UnityEngine;

[CreateAssetMenu(menuName = "TD/Abilities/Ranger/Option_Crit20")]
public class RangerOptionCrit20 : AbilitySO, IPassiveAbility
{
    public override void Activate(TowerInstance user, GameObject target) { }
    public void ApplyPassive(TowerInstance user) => user.stats.critChance += 0.2f;
}