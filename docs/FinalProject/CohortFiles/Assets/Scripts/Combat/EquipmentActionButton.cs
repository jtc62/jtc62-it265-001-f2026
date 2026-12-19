using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class EquipmentActionButton : MonoBehaviour
{
    public Image equipmentIcon;
    public TMP_Text equipmentNameText;
    public TMP_Text costText;

    private EquipmentData equipmentData;
    private BattleManager battleManager;
    private bool isPlayer1;

    public void Setup(EquipmentData data, BattleManager manager, bool player1)
    {
        equipmentData = data;
        battleManager = manager;
        isPlayer1 = player1;

        equipmentNameText.text = data.equipmentName;
        costText.text = $"Action: {data.actionCost} | Order: {data.orderCost}";

        if (data.icon != null)
            equipmentIcon.sprite = data.icon;

        // Add click listener
        Button button = GetComponent<Button>();
        if (button != null)
            button.onClick.AddListener(OnEquipmentClicked);

        // Add hover listener for description
        EventTrigger trigger = GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry pointerEnter = new EventTrigger.Entry();
        pointerEnter.eventID = EventTriggerType.PointerEnter;
        pointerEnter.callback.AddListener((data) => { ShowDescription(); });
        trigger.triggers.Add(pointerEnter);
    }

    private void ShowDescription()
    {
        battleManager.ShowEquipmentDescription(equipmentData);
    }

    private void OnEquipmentClicked()
    {
        BattleManager.TurnState currentTurn = battleManager.currentTurn;

        // Check unit type restriction
        if (equipmentData.hasUnitRestriction)
        {
            BattleUnit selectedUnit = battleManager.GetSelectedFriendlyUnit();
            
            if (selectedUnit == null || !equipmentData.allowedUnitTypes.Contains(selectedUnit.unitData.unitType))
            {
                Debug.Log($"This equipment can only be used by: {string.Join(", ", equipmentData.allowedUnitTypes)}");
                return;
            }
        }

        // Check if player has enough ORDERs
        if (!battleManager.TrySpendPlayerOrder(currentTurn, equipmentData.orderCost))
        {
            Debug.Log("Not enough ORDERs!");
            return;
        }

        Debug.Log($"Used equipment: {equipmentData.equipmentName}");
        battleManager.ApplyEquipmentEffect(equipmentData, isPlayer1);
    }
}