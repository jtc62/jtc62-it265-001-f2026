using UnityEngine;
using System.Collections.Generic;

public class PlayerArmy : MonoBehaviour
{
    public UnitData[] formation = new UnitData[4];
    public UnitData[] deployedFormation = new UnitData[4];

    public List<UnitData> selectedUnits = new List<UnitData>();
    public List<EquipmentData> selectedEquipment = new List<EquipmentData>();  // 6-card deck

    // Runtime tracking during battle
    public List<EquipmentData> equipmentHand = new List<EquipmentData>();     // Max 3 cards
    public List<EquipmentData> equipmentDeck = new List<EquipmentData>();     // Remaining cards

    public int UsedSlots()
    {
        int total = 0;

        foreach (UnitData unit in formation)
        {
            if (unit != null)
                total++;
        }

        return total;
    }
}