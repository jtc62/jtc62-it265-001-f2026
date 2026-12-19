using UnityEngine;
using UnityEngine.UI;

public class BattleUnitButton : MonoBehaviour
{
    public BattleUnit battleUnit;

    private BattleManager battleManager;

    public bool belongsToPlayer1;

    public void Setup(BattleUnit unit, BattleManager manager, bool isPlayer1)
    {
        battleUnit = unit;
        battleManager = manager;

        belongsToPlayer1 = isPlayer1;

        GetComponent<Button>().onClick.AddListener(OnButtonPressed);
    }

    public void OnButtonPressed()
    {
        battleManager.SelectUnit(battleUnit, belongsToPlayer1);
    }
}