using UnityEngine;

[CreateAssetMenu(menuName = "TD/Abilities/Ranger/Option_AttackSpeed15")]
public class RangerOptionAttackSpeed15 : AbilitySO, IPassiveAbility
{
    public override void Activate(TowerInstance user, GameObject target) { }
    public void ApplyPassive(TowerInstance user) => user.stats.attackSpeed *= 1.15f;
}