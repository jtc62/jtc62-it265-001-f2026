using UnityEngine;
using UnityEngine.UI;

public class UnitButton : MonoBehaviour
{
    public UnitData unitData;

    public ArmyBuilderManager armyBuilderManager;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnButtonPressed()
    {
        bool success =
            armyBuilderManager.SelectUnit(unitData);

        if (success)
        {
            button.interactable = false;
        }
    }

    public void EnableButton()
    {
        button.interactable = true;
    }
}