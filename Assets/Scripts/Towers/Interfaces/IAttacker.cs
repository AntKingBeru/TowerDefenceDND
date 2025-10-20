public interface IAttacker
{
    void Attack();
    float AttackRange { get; }
    float AttackSpeed { get; set; }
    float Damage { get; set; }
}