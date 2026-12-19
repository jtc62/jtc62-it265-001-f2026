using UnityEngine;
using TMPro;

public class InfoPanelManager : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text typeText;
    public TMP_Text hpText;
    public TMP_Text armorText;
    public TMP_Text slotsText;
    public TMP_Text descriptionText;

    public void DisplayUnit(UnitData unit)
    {
        titleText.text = unit.unitName;

        typeText.text =
            "Type: " + unit.unitType;

        hpText.text =
            "HP: " + unit.maxHP;

        armorText.text =
            "Armor: " + unit.armor;

        slotsText.text =
            "Size: " + unit.slotsRequired;

        descriptionText.text =
            unit.description;
    }

    public void DisplayEquipment(
        EquipmentData equipment)
    {
        titleText.text =
            equipment.equipmentName;

        typeText.text =
            "Equipment";

        hpText.text = "";
        armorText.text = "";
        slotsText.text = "";

        descriptionText.text =
            equipment.description;
    }

    public void ClearPanel()
    {
        titleText.text = "";

        typeText.text = "";

        hpText.text = "";

        armorText.text = "";

        slotsText.text = "";

        descriptionText.text =
            "Hover over a Unit or Equipment to see its stats.";
    }
}