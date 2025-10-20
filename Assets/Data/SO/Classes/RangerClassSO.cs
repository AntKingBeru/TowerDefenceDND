using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "TD/Classes/Ranger")]
public class RangerClassSO : TowerClassSO
{
    [Header("Per-Level Auto Scaling")]
    public StatScalingEntry[] perLevelScaling;

    private void OnValidate()
    {
        towerType = TowerType.Ranged;
        classId = "ranger";
        displayName = "Ranger";
        baseRange = 2f;
        baseDamage = 1f;
        baseAttackSpeed = 1f;
        baseHp = 100f;
    }
}