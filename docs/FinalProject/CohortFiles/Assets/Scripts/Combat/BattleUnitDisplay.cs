using UnityEngine;
using TMPro;

public class BattleUnitDisplay : MonoBehaviour
{
    public TMP_Text unitNameText;
    public TMP_Text hpText;
    public TMP_Text armorText;
    public TMP_Text actionText;

    private BattleUnit battleUnit;

    public void Setup(BattleUnit unit)
    {
        battleUnit = unit;

        Refresh();
    }

    public void Refresh()
    {
        if (battleUnit == null)
            return;

        unitNameText.text = battleUnit.unitData.unitName;

        hpText.text =
            "HP: " + battleUnit.currentHP;

        armorText.text =
            "Armor: " + battleUnit.currentArmor;

        actionText.text =
            "AP: " + battleUnit.actionsRemaining;
    }

    public void Clear()
    {
        battleUnit = null;
        unitNameText.text = "";
        hpText.text = "";
        armorText.text = "";
        actionText.text = "";
    }
}