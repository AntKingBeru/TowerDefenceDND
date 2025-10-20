[System.Serializable]
public struct TowerStats
{
    public float maxHp, currentHp;
    public float damage, attackSpeed, range;
    public float critChance; // 0-1
    public int extraTargets; // Multi-shot capability
}