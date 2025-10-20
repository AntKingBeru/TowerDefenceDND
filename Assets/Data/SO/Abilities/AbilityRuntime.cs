using UnityEngine;

[System.Serializable]
public class AbilityRuntime
{
    public string id;
    public AbilitySO source;
    public float cooldownRemaining;

    public AbilityRuntime(AbilitySO so)
    {
        source = so;
        id = so.abilityId;
        cooldownRemaining = 0f;
    }
    
    public bool IsReady() => cooldownRemaining <= 0f;

    public void TickCooldown(float deltaTime)
    {
        if (cooldownRemaining > 0f)
        {
            cooldownRemaining -= deltaTime;
        }
    }
    
    public void TriggerCooldown() => cooldownRemaining = source.cooldown;
}