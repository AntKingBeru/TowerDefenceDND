using UnityEngine;

[CreateAssetMenu(menuName = "TD/Abilities/Ranger/Option_AttackSpeed10")]
public class RangerOptionAttackSpeed10 : AbilitySO, IPassiveAbility
{
    public override void Activate(TowerInstance user, GameObject target) { }
    public void ApplyPassive(TowerInstance user) => user.stats.attackSpeed *= 1.1f;
}