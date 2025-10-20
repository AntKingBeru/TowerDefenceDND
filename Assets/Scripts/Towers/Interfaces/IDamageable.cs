public interface IDamageable
{
    float CurrentHp { get; }
    float MaxHp { get; }
    void ApplyDamage(float damage);
    void Heal(float amount);
}