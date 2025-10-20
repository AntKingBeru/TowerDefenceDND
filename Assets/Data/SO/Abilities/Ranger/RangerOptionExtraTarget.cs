using UnityEngine;

[CreateAssetMenu(menuName = "TD/Abilities/Ranger/Option_ExtraTarget")]
public class RangerOptionExtraTarget : AbilitySO, IPassiveAbility
{
    public override void Activate(TowerInstance user, GameObject target) { }
    public void ApplyPassive(TowerInstance user) => user.stats.extraTargets += 1;
}