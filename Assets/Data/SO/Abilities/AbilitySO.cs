using UnityEngine;

public enum AbilityTarget
{
    Self,
    Ally,
    Enemy,
    Area
}

public abstract class AbilitySO : ScriptableObject
{
    public string abilityId;
    public string displayName;
    [TextArea] public string description;
    public float cooldown;
    public AbilityTarget targetType;

    // Create a runtime instance to track cooldowns/duration
    public virtual AbilityRuntime CreateRuntime() => new AbilityRuntime(this);

    // Implement effect - virtual so designer can subclass concrete effects
    public abstract void Activate(TowerInstance user, GameObject target);
}