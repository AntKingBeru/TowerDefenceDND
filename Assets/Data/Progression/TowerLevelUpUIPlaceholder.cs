using UnityEngine;

public class TowerLevelUpUIPlaceholder : MonoBehaviour
{
    [Header("Events (UI consumes these)")]
    public AbilitySelectedEvent onAbilitySelected;

    private LevelUpChoiceContext _currentContext;
    private bool _awaitingChoice;

    public void RegisterTower(TowerInstance tower)
    {
        tower.OnBreakpointLevel += OnTowerBreakpointLevel;
    }

    private void OnTowerBreakpointLevel(LevelUpChoiceContext ctx)
    {
        _currentContext = ctx;
        _awaitingChoice = true;

        Debug.Log($"[UI] Tower {ctx.Tower.name} reached level {ctx.Level}.");
        Debug.Log($"[UI] Option A: {ctx.OptionA.name}");
        Debug.Log($"[UI] Option B: {ctx.OptionB.name}");

        // This is where the proper UI Toolkit will later show a popup.
        // For now, we just wait for a manual call to PickOptionA() / PickOptionB().
    }

    public void PickOptionA()
    {
        if (!_awaitingChoice) return;
        _awaitingChoice = false;
        onAbilitySelected?.Invoke(_currentContext.Tower, _currentContext.OptionA);
    }

    public void PickOptionB()
    {
        if (!_awaitingChoice) return;
        _awaitingChoice = false;
        onAbilitySelected?.Invoke(_currentContext.Tower, _currentContext.OptionB);
    }
}
