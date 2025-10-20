using System;
using System.Collections.Generic;
using UnityEngine;

public class TowerInstance : MonoBehaviour, IAttacker, IDamageable, IAbilityUser
{
    public event Action<LevelUpChoiceContext> OnBreakpointLevel; // subscribe from UI later
    
    public TowerStats stats;
    public TowerClassSO towerClass;
    public RaceSO race;
    public int level = 1;
    public int xp;
    
    // Abilities
    private readonly List<AbilityRuntime> _abilities = new();
    
    // Attack properties
    public float AttackRange => stats.range;
    public float AttackSpeed
    {
        get => stats.attackSpeed;
        set => stats.attackSpeed = value;
    }

    public float Damage
    {
        get => stats.damage;
        set => stats.damage = value;
    }
    
    public float CurrentHp => stats.currentHp;
    public float MaxHp => stats.maxHp;

    public void ConfigureFromPreset(PresetSlotData preset, TowerClassSO classSo, RaceSO raceSo)
    {
        towerClass = classSo;
        race = raceSo;
        stats = new TowerStats
        {
            maxHp = preset.hp + classSo.baseHp + raceSo.hpModifier,
            currentHp = preset.hp + classSo.baseHp + raceSo.hpModifier,
            damage = preset.damage + classSo.baseDamage + raceSo.damageModifier,
            attackSpeed = preset.attackSpeed + classSo.baseAttackSpeed + raceSo.attackSpeedModifier,
            range = classSo.baseRange
        };
        
        // Add starting abilities
        if (classSo.startingAbility != null)
        {
            AddAbility(classSo.startingAbility.CreateRuntime());
            
            // If this is a passive ability, apply it immediately
            if (classSo.startingAbility is IPassiveAbility passiveClassAbility)
                passiveClassAbility.ApplyPassive(this);
        }

        if (raceSo.racialAbility == null) return;
        {
            AddAbility(raceSo.racialAbility.CreateRuntime());
            
            // If this is a passive ability, apply it immediately
            if (raceSo.racialAbility is IPassiveAbility passiveClassAbility)
                passiveClassAbility.ApplyPassive(this);
        }
    }

    private void Update()
    {
        // Tick cooldowns
        var deltaTime = Time.deltaTime;
        foreach (var ability in _abilities)
        {
            ability.TickCooldown(deltaTime);
        }
        
        // Simple attack loop - use the targeting component in a real implementation
        // Attack() may be called by attack scheduler or coroutine based on AttackSpeed
    }

    public void Attack()
    {
        // TODO: add attack logic
    }

    public void ApplyDamage(float amount)
    {
        stats.currentHp -= amount;
        if (stats.currentHp <= 0f) Die();
    }

    public void Heal(float amount)
    {
        stats.currentHp  = Mathf.Min(stats.currentHp + amount, stats.maxHp);
    }

    public void AddAbility(AbilityRuntime ability)
    {
        _abilities.Add(ability);
    }

    public void UseAbility(string abilityId)
    {
        var runtime = _abilities.Find(a => a.id == abilityId);
        if (runtime == null || !runtime.IsReady()) return;
        runtime.source.Activate(this, null);
        runtime.TriggerCooldown();
    }

    private static void Die()
    {
        // TODO: add death logic
    }
    
    // Leveling Helpers
    public void GetXp(int amount)
    {
        xp += amount;
        // Example level threshold logic
        var xpForNextLevel = LevelXpRequirement(level);
        while (xp >= xpForNextLevel)
        {
            xp -= xpForNextLevel;
            LevelUp();
            xpForNextLevel = LevelXpRequirement(level);
        }
    }

    public void ApplyLevelScaling(int newLevel)
    {
        if (towerClass is not RangerClassSO ranger) return;
        foreach (var s in ranger.perLevelScaling)
        {
            if (s.level == newLevel)
            {
                stats.damage *= 1f + s.damagePercent;
                stats.maxHp  *= 1f + s.hpPercent;
                stats.attackSpeed *= 1f + s.attackSpeedPercent;
                stats.critChance += s.critChanceAdd;
                stats.extraTargets += s.extraTargets;
                stats.currentHp = stats.maxHp;
                break;
            }
        }
    }

    public void UnlockAbility(AbilitySO ability)
    {
        var runtime = ability.CreateRuntime();
        AddAbility(runtime);

        // Auto-apply passive modifiers
        if (ability is IPassiveAbility passive)
            passive.ApplyPassive(this);
    }

    public void OnAbilityChosen(TowerInstance tower, AbilitySO ability)
    {
        // This is only invoked when THIS tower was upgraded
        if (tower == this)
            UnlockAbility(ability);
    }

    private void LevelUp()
    {
        level++;
        
        ApplyLevelScaling(level);
        
        // Check if this is a breakpoint level
        var choice = towerClass.GetAbilityChoiceForLevel(level);
        if (choice != null)
        {
            // Push context out to the UI layer
            OnBreakpointLevel?.Invoke(new LevelUpChoiceContext(this, choice, level));
        }
    }

    private AbilitySO[] GetOptionsForLevel(int lvl)
    {
        return lvl switch
        {
            3 => towerClass.level3Options,
            6 => towerClass.level6Options,
            9 => towerClass.level9Options,
            12 => towerClass.level12Options,
            _ => Array.Empty<AbilitySO>()
        };
    }
    
    private static int LevelXpRequirement(int lvl) => 100 + (lvl - 1) * 50; // Example formula
}