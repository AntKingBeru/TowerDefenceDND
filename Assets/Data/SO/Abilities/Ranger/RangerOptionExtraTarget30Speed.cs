using UnityEngine;

[CreateAssetMenu(menuName = "TD/Abilities/Ranger/Option_ExtraTarget30Speed")]
public class RangerOptionExtraTarget30Speed : AbilitySO, IPassiveAbility
{
    public override void Activate(TowerInstance user, GameObject target) { }
    public void ApplyPassive(TowerInstance user)
    {
        user.stats.extraTargets += 1;
        user.stats.attackSpeed *= 1.30f;
    }
}