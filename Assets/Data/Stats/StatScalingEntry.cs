using System;
using UnityEngine;

[Serializable]
public struct StatScalingEntry
{
    [Range(1, 12)] public int level;
    [Tooltip("Additive multipliers (e.g. 0.05 = +5%)")] public float damagePercent;
    public float hpPercent;
    public float attackSpeedPercent;
    public float critChanceAdd; // flat +%, not a multiplier
    public int extraTargets;
}