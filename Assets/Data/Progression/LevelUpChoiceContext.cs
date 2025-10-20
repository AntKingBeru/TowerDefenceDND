public struct LevelUpChoiceContext
{
    public TowerInstance Tower;
    public AbilitySO OptionA;
    public AbilitySO OptionB;
    public int Level;

    public LevelUpChoiceContext(TowerInstance tower, AbilityChoice choice, int level)
    {
        Tower = tower;
        OptionA = choice.optionA;
        OptionB = choice.optionB;
        Level = level;
    }
}
