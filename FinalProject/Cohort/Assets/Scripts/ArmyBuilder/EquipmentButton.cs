using UnityEngine;
using UnityEngine.UI;

public class EquipmentButton : MonoBehaviour
{
    public EquipmentData equipmentData;
    public ArmyBuilderManager armyBuilderManager;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnButtonPressed()
    {
        bool success =
            armyBuilderManager.SelectEquipment(
                equipmentData);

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