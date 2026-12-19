using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class EquipmentDisplay : MonoBehaviour
{
    public Transform equipmentPanelPlayer1;
    public Transform equipmentPanelPlayer2;

    public GameObject equipmentButtonPrefab;

    private List<EquipmentActionButton> player1EquipmentButtons = new List<EquipmentActionButton>();
    private List<EquipmentActionButton> player2EquipmentButtons = new List<EquipmentActionButton>();

    private BattleManager battleManager;

    private void Start()
    {
        battleManager = GetComponent<BattleManager>();
    }

    public void RefreshEquipmentDisplay(PlayerArmy player1Army, PlayerArmy player2Army)
    {
        RefreshPlayerEquipment(player1Army, equipmentPanelPlayer1, player1EquipmentButtons, true);
        RefreshPlayerEquipment(player2Army, equipmentPanelPlayer2, player2EquipmentButtons, false);
    }

    private void RefreshPlayerEquipment(PlayerArmy army, Transform panel, List<EquipmentActionButton> buttons, bool isPlayer1)
    {
        // Clear existing buttons
        foreach (EquipmentActionButton button in buttons)
        {
            Destroy(button.gameObject);
        }
        buttons.Clear();

        // Create new buttons for each card in hand
        foreach (EquipmentData equipment in army.equipmentHand)
        {
            GameObject buttonObj = Instantiate(equipmentButtonPrefab, panel);
            EquipmentActionButton equipButton = buttonObj.GetComponent<EquipmentActionButton>();

            if (equipButton != null)
            {
                equipButton.Setup(equipment, battleManager, isPlayer1);
                buttons.Add(equipButton);
            }
        }
    }

    public void UseEquipment(EquipmentData equipment, bool isPlayer1)
    {
        PlayerArmy army = isPlayer1 ? battleManager.player1Army : battleManager.player2Army;

        // Remove from hand
        if (army.equipmentHand.Contains(equipment))
        {
            army.equipmentHand.Remove(equipment);
        }

        // Draw replacement if deck has cards
        if (army.equipmentDeck.Count > 0 && army.equipmentHand.Count < 3)
        {
            army.equipmentHand.Add(army.equipmentDeck[0]);
            army.equipmentDeck.RemoveAt(0);
        }

        // Refresh display
        RefreshEquipmentDisplay(battleManager.player1Army, battleManager.player2Army);
    }
}
