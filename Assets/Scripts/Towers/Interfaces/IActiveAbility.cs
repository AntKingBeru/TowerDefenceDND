using UnityEngine;

public interface IActiveAbility
{
    void TriggerActive(TowerInstance user, GameObject target);
}