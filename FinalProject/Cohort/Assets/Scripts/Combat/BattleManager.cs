using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class BattleManager : MonoBehaviour
{
    public PlayerArmy player1Army;
    public PlayerArmy player2Army;

    public TMP_Text[] player1Slots;
    public TMP_Text[] player2Slots;

    public TMP_Text turnText;

    private BattleUnit[] player1Units = new BattleUnit[4];

    private BattleUnit[] player2Units = new BattleUnit[4];

    private int currentPhase = 1;
    public TMP_Text phaseText;

    public TMP_Text player1OrderText;
    public TMP_Text player2OrderText;

    private int player1Orders = 0;
    private int player2Orders = 0;

    private const int BASE_ORDER_GAIN = 2;
    private const int MAX_ORDERS = 6;

    //public BattleUnit activeUnit;
    //public TMP_Text activeUnitText;

    public BattleUnitDisplay[] player1Displays;
    public BattleUnitDisplay[] player2Displays;

    private BattleUnit selectedFriendlyUnit;
    public TMP_Text selectedUnitText;

    public BattleUnitButton[] player1Buttons;
    public BattleUnitButton[] player2Buttons;

    public Transform actionPanel;
    public GameObject actionButtonPrefab;
    private string selectedAction;
    public TMP_Text actionDescriptionText;
    public GameObject confirmActionButton;

    private bool selectingTarget = false;

    public TMP_Text equipmentDescriptionText;

    public enum TurnState
    {
        Player1,
        Player2
    }

    public TurnState currentTurn;

    private void Start()
    {
        player1Army = GameManager.Instance.player1Army;

        player2Army = GameManager.Instance.player2Army;

        Debug.Log("Player1 Units: " + player1Army.selectedUnits.Count);
        Debug.Log("Player2 Units: " + player2Army.selectedUnits.Count);

        CreateBattleUnits();

        for (int i = 0; i < 4; i++)
        {
            if (player1Units[i] != null)
            {
                player1Displays[i].Setup(player1Units[i]);

                player1Buttons[i].Setup(player1Units[i], this, true);
            }

            if (player2Units[i] != null)
            {
                player2Displays[i].Setup(player2Units[i]);

                player2Buttons[i].Setup(player2Units[i], this, false);
            }
        }

        Debug.Log(player1Units[0] != null
            ? player1Units[0].unitData.unitName
            : "Player1 Slot 1 Empty");

        Debug.Log(player2Units[0] != null
            ? player2Units[0].unitData.unitName
            : "Player2 Slot 1 Empty");

        RefreshBattlefield();

        currentTurn = TurnState.Player1;

        // Generate initial ORDERs for both players
        GainPlayerOrders(TurnState.Player1, BASE_ORDER_GAIN);
        GainPlayerOrders(TurnState.Player2, BASE_ORDER_GAIN);

        UpdatePhaseUI();
        UpdateTurnUI();
        confirmActionButton.SetActive(false);

        // Initialize equipment decks
        InitializeEquipmentDecks();
    }

    private void RefreshBattlefield()
    {
        for (int i = 0; i < 4; i++)
        {
            player1Slots[i].text =
                player1Army.deployedFormation[i]
                == null
                ? "[ ]"
                : player1Army
                .deployedFormation[i]
                .unitName;

            player2Slots[i].text =
                player2Army.deployedFormation[i]
                == null
                ? "[ ]"
                : player2Army
                .deployedFormation[i]
                .unitName;
        }
    }

    public void EndTurn()
    {
        selectedFriendlyUnit = null;
        selectedAction = null;
        selectingTarget = false;

        selectedUnitText.text = "Selected: None";
        actionDescriptionText.text = "Choose a unit and action.";

        if (currentTurn == TurnState.Player1)
        {
            currentTurn = TurnState.Player2;
        }
        else
        {
            currentTurn = TurnState.Player1;
        }

        UpdateTurnUI();
    }

    private void UpdateTurnUI()
    {
        turnText.text =
            currentTurn ==
            TurnState.Player1
            ? "Player 1 Turn"
            : "Player 2 Turn";
    }

    private void CreateBattleUnits()
    {
        var player1Created = new System.Collections.Generic.Dictionary<UnitData, BattleUnit>();
        var player2Created = new System.Collections.Generic.Dictionary<UnitData, BattleUnit>();

        for (int i = 0; i < 4; i++)
        {
            UnitData p1Data = player1Army.deployedFormation[i];

            if (p1Data != null)
            {
                if (!player1Created.ContainsKey(p1Data))
                {
                    player1Created[p1Data] = new BattleUnit(p1Data);
                }

                player1Units[i] = player1Created[p1Data];
            }

            UnitData p2Data = player2Army.deployedFormation[i];

            if (p2Data != null)
            {
                if (!player2Created.ContainsKey(p2Data))
                {
                    player2Created[p2Data] = new BattleUnit(p2Data);
                }

                player2Units[i] = player2Created[p2Data];
            }
        }
    }

    private void UpdatePhaseUI()
    {
        phaseText.text = "Phase: " + currentPhase;
        UpdateOrderUI();
    }

    private void UpdateOrderUI()
    {
        if (player1OrderText != null)
            player1OrderText.text = "Orders: " + player1Orders + "/" + MAX_ORDERS;

        if (player2OrderText != null)
            player2OrderText.text = "Orders: " + player2Orders + "/" + MAX_ORDERS;
    }

    public void SelectUnit(BattleUnit unit, bool belongsToPlayer1)
    {
        bool isFriendly = (currentTurn == TurnState.Player1 && belongsToPlayer1) || (currentTurn == TurnState.Player2 && !belongsToPlayer1);

        // Target selection
        if (selectingTarget)
        {
            if (isFriendly)
            {
                Debug.Log("You must select an enemy target.");
                return;
            }

            SelectTarget(unit);
            return;
        }

        // Normal unit selection
        if (!isFriendly)
        {
            Debug.Log("You cannot select enemy units.");
            return;
        }

        if (unit.currentHP <= 0)
        {
            Debug.Log("This unit has been defeated.");
            return;
        }

        if (unit.actionsRemaining <= 0)
        {
            Debug.Log("This unit has no actions remaining.");
            return;
        }

        selectedFriendlyUnit = unit;

        selectedAction = null;
        selectingTarget = false;

        selectedUnitText.text = "Selected: " + unit.unitData.unitName;

        actionDescriptionText.text = "Choose an action.";

        GenerateActions(unit);

        Debug.Log("Selected " + unit.unitData.unitName);
    }

    private void GenerateActions(BattleUnit unit)
    {
        ClearActionButtons();

        // Add repositioning as a free action for Infantry
        if (unit.unitData.unitType == UnitType.Infantry)
        {
            CreateActionButton("Reposition (WiP)");
        }

        // Add unit-specific actions from UnitData
        if (unit.unitData.availableActions == null || unit.unitData.availableActions.Count == 0)
        {
            Debug.Log($"No actions available for {unit.unitData.unitName}");
            return;
        }

        foreach (UnitAction action in unit.unitData.availableActions)
        {
            CreateActionButton(action.actionName);
        }
    }

    private void CreateActionButton(string actionName)
    {
        GameObject button = Instantiate(actionButtonPrefab, actionPanel);

        ActionButton actionButton = button.GetComponent<ActionButton>();

        actionButton.Setup(actionName, this);
    }

    public void SelectAction(string actionName)
    {
        if (selectedFriendlyUnit == null)
        {
            Debug.Log("Select a unit first.");
            return;
        }

        // Handle free repositioning for Infantry
        if (actionName == "Reposition (Free)")
        {
            Debug.Log($"{selectedFriendlyUnit.unitData.unitName} can reposition. (Functionality pending UI unit movement)");
            return;
        }

        if (!selectedFriendlyUnit.CanAct())
        {
            Debug.Log("Unit has no actions remaining.");
            return;
        }

        UnitAction action = selectedFriendlyUnit.unitData.availableActions
            .Find(a => a.actionName == actionName);

        if (action == null)
        {
            Debug.Log("Action not found.");
            return;
        }

        selectedAction = actionName;

        // Determine if we need target selection
        if (action.actionType == UnitAction.ActionType.SingleTarget || 
            action.actionType == UnitAction.ActionType.Heal)
        {
            selectingTarget = true;
        }
        else
        {
            selectingTarget = false;
        }

        confirmActionButton.SetActive(!selectingTarget);
        actionDescriptionText.text = action.description;

        Debug.Log("Awaiting target selection");
    }

    private void SelectTarget(BattleUnit target)
    {
        if (!selectingTarget)
            return;

        if (selectedFriendlyUnit == null || target == null)
        {
            Debug.Log("Invalid target.");
            return;
        }

        UnitAction action = selectedFriendlyUnit.unitData.availableActions
            .Find(a => a.actionName == selectedAction);

        if (action == null)
            return;

        // Check if it's a heal action
        if (action.actionType == UnitAction.ActionType.Heal)
        {
            // Validate target is friendly
            bool isFriendlyTarget = IsTargetFriendly(target);
            if (!isFriendlyTarget)
            {
                Debug.Log("You can only heal friendly units!");
                return;
            }

            // Validate unit type restriction
            if (action.isHealAction && target.unitData.unitType != action.healTargetType)
            {
                Debug.Log($"This healing can only target {action.healTargetType} units!");
                return;
            }

            // Spend ORDER
            if (!TrySpendPlayerOrder(currentTurn, action.orderCost))
            {
                Debug.Log("Not enough ORDERs!");
                return;
            }

            // Heal target
            int amountHealed = target.Heal(action.healing);
            selectedFriendlyUnit.actionsRemaining--;

            Debug.Log($"{selectedFriendlyUnit.unitData.unitName} healed {target.unitData.unitName} for {amountHealed} HP!");

            RefreshAllUnitDisplays();
            AdvanceTurn();
            ClearCombatSelection();
            return;
        }

        // Standard single-target damage action
        if (!IsValidTarget(target, action))
        {
            Debug.Log("Target is out of range for this action.");
            return;
        }

        if (!TrySpendPlayerOrder(currentTurn, action.orderCost))
        {
            Debug.Log("Not enough ORDERs!");
            selectingTarget = false;
            return;
        }

        int damageDealt = target.TakeDamage(action.damage, action.ignoreArmor);
        if (action.armorShred > 0)
            target.ShredArmor(action.armorShred);

        selectedFriendlyUnit.actionsRemaining--;

        Debug.Log($"{selectedFriendlyUnit.unitData.unitName} used {selectedAction} on {target.unitData.unitName} for {damageDealt} damage!");

        if (target.IsDead())
            HandleUnitDeath(target);

        RefreshAllUnitDisplays();
        AdvanceTurn();
        ClearCombatSelection();
    }

    private bool IsTargetFriendly(BattleUnit target)
    {
        // Check if target is in the same team as attacker
        if (currentTurn == TurnState.Player1)
        {
            return System.Array.Exists(player1Units, unit => unit == target);
        }
        else
        {
            return System.Array.Exists(player2Units, unit => unit == target);
        }
    }

    private bool IsValidTarget(BattleUnit target, UnitAction action)
    {
        // Check if target is in valid rank range
        // You'll need to track unit positions, so this is pseudo-code
        // return targetRank >= action.rankMin && targetRank <= action.rankMax;
        return true; // For now
    }

    /*
    public void ConfirmSelectedAction()
    {
        if (selectedFriendlyUnit == null || string.IsNullOrEmpty(selectedAction))
        {
            Debug.Log("No action selected.");
            return;
        }

        UnitAction action = selectedFriendlyUnit.unitData.availableActions
            .Find(a => a.actionName == selectedAction);

        if (action == null || !selectedFriendlyUnit.CanAct())
            return;

        // VALIDATE the action CAN be used before spending resources
        switch (action.actionType)
        {
            case UnitAction.ActionType.AreaRanks:
            case UnitAction.ActionType.AreaAll:
            case UnitAction.ActionType.Utility:
                break; // These can proceed
            default:
                Debug.Log("Cannot confirm this action type.");
                return;
        }

        // NOW spend the ORDER (after validation passes)
        if (!TrySpendPlayerOrder(currentTurn, action.orderCost))
        {
            Debug.Log("Not enough ORDERs for this action!");
            return;
        }

        // Spend the ACTION TOKEN
        selectedFriendlyUnit.actionsRemaining--;

        // Now resolve
        switch (action.actionType)
        {
            case UnitAction.ActionType.AreaRanks:
                ResolveAreaAction(action, action.rankMin, action.rankMax);
                break;
            case UnitAction.ActionType.AreaAll:
                ResolveAreaAction(action, 1, 4);
                break;
            case UnitAction.ActionType.Utility:
                ResolveUtilityAction(action);
                break;
        }

        RefreshAllUnitDisplays();
        
        if (!CheckVictory())
            AdvanceTurn();

        ClearCombatSelection();
    }
    
    private void ResolveAreaAction(UnitAction action, int startRank, int endRank)
    {
        if (!selectedFriendlyUnit.CanAct())
            return;

        BattleUnit[] enemies = GetEnemyUnits();
        DealAreaDamage(enemies, startRank, endRank, action.damage);

        selectedFriendlyUnit.actionsRemaining--;
        RefreshAllUnitDisplays();

        if (!CheckVictory())
            AdvanceTurn();

        ClearCombatSelection();
    }
    */
    public void ConfirmSelectedAction()
    {
        if (selectedFriendlyUnit == null || string.IsNullOrEmpty(selectedAction))
        {
            Debug.Log("No action selected.");
            return;
        }

        UnitAction action = selectedFriendlyUnit.unitData.availableActions.Find(a => a.actionName == selectedAction);

        if (action == null)
            return;

        // Validate Action Tokens
        if (selectedFriendlyUnit.IsDead() || selectedFriendlyUnit.actionsRemaining < action.actionCost || action.actionCost < 0 || action.orderCost < 0)
        {
            Debug.Log("Unit cannot afford this action.");
            return;
        }

        // Validate supported action types
        switch (action.actionType)
        {
            case UnitAction.ActionType.AreaRanks:
            case UnitAction.ActionType.AreaAll:
            case UnitAction.ActionType.Utility:
                break;

            default:
                Debug.Log("Cannot confirm this action type.");
                return;
        }

        // Validate Rank configuration
        if (action.actionType == UnitAction.ActionType.AreaRanks)
        {
            if (action.rankMin < 1 || action.rankMax > 4 || action.rankMin > action.rankMax)
            {
                Debug.Log("Invalid target rank range.");
                return;
            }
        }

        // Spend ORDERs
        if (!TrySpendPlayerOrder(currentTurn, action.orderCost))
        {
            Debug.Log("Not enough ORDERs.");
            return;
        }

        // Spend ACTION Tokens
        selectedFriendlyUnit.actionsRemaining -= action.actionCost;

        // Execute action
        switch (action.actionType)
        {
            case UnitAction.ActionType.AreaRanks:
                ResolveAreaAction(action, action.rankMin, action.rankMax);
                break;

            case UnitAction.ActionType.AreaAll:
                ResolveAreaAction(action,1, 4);
                break;

            case UnitAction.ActionType.Utility:
                ResolveUtilityAction(action);
                break;
        }

        // Update battlefield
        RefreshAllUnitDisplays();

        // Check victory and advance turn
        if (!CheckVictory())
        {
            AdvanceTurn();
        }

        ClearCombatSelection();
    }


    private void ResolveAreaAction(UnitAction action, int startRank,int endRank)
    {
        BattleUnit[] enemies = GetEnemyUnits();

        DealAreaDamage(enemies, startRank, endRank, action.damage);
    }

    private void ResolveUtilityAction(UnitAction action)
    {
        if (!selectedFriendlyUnit.CanAct())
            return;

        switch (action.actionName)
        {
            case "Issue Orders":
                // Field Officer gains 2 ORDERs
                GainPlayerOrders(currentTurn, 2);
                Debug.Log($"{selectedFriendlyUnit.unitData.unitName} issued orders! +2 ORDERs");
                break;

            case "Field Repair":
                // Combat Engineers remove 1 shred
                Debug.Log($"{selectedFriendlyUnit.unitData.unitName} repaired armor!");
                break;

                // Add more utility actions as needed
        }

        selectedFriendlyUnit.actionsRemaining--;
        RefreshAllUnitDisplays();

        if (!CheckVictory())
            AdvanceTurn();

        ClearCombatSelection();
    }

    private void RefreshAllUnitDisplays()
    {
        for (int i = 0; i < 4; i++)
        {
            if (player1Units[i] != null && !player1Units[i].IsDead())
            {
                player1Displays[i].Refresh();
            }
            else
            {
                player1Displays[i].Clear();
            }

            if (player2Units[i] != null && !player2Units[i].IsDead())
            {
                player2Displays[i].Refresh();
            }
            else
            {
                player2Displays[i].Clear();
            }
        }
    }

    private bool CanUseOpenFire(BattleUnit attacker)
    {
        if (attacker == null)
            return false;

        if (attacker.unitData.unitType != UnitType.Infantry)
        {
            Debug.Log("Only Infantry can use Open Fire.");
            return false;
        }

        if (!attacker.CanAct())
        {
            Debug.Log("This unit cannot act.");
            return false;
        }

        return true;
    }

    private void ClearActionButtons()
    {
        foreach (Transform child in actionPanel)
        {
            Destroy(child.gameObject);
        }
    }

    private bool HasAvailableActions(BattleUnit[] units)
    {
        foreach (BattleUnit unit in units)
        {
            if (unit != null && unit.CanAct())
            {
                return true;
            }
        }

        return false;
    }

    private void AdvanceTurn()
    {
        ClearCombatSelection();

        bool p1CanAct = HasAvailableActions(player1Units);
        bool p2CanAct = HasAvailableActions(player2Units);

        // Both players exhausted their actions.
        if (!p1CanAct && !p2CanAct)
        {
            StartNextPhase();
            return;
        }

        // Player 1 just acted.
        if (currentTurn == TurnState.Player1)
        {
            if (p2CanAct)
            {
                currentTurn = TurnState.Player2;
            }
            else
            {
                currentTurn = TurnState.Player1;
            }
        }
        // Player 2 just acted.
        else
        {
            if (p1CanAct)
            {
                currentTurn = TurnState.Player1;
            }
            else
            {
                currentTurn = TurnState.Player2;
            }
        }

        UpdateTurnUI();
    }

    private void ClearCombatSelection()
    {
        selectedFriendlyUnit = null;
        selectedAction = null;
        selectingTarget = false;
        confirmActionButton.SetActive(false);
        selectedUnitText.text = "Selected: None";
        actionDescriptionText.text = "Select a unit and choose an action.";
        ClearActionButtons();
    }

    private void StartNextPhase()
    {
        currentPhase++;

        // Generate base ORDERs for each player
        GainPlayerOrders(TurnState.Player1, BASE_ORDER_GAIN);
        GainPlayerOrders(TurnState.Player2, BASE_ORDER_GAIN);

        RefreshUnitActions(player1Units);
        RefreshUnitActions(player2Units);

        // Draw new equipment cards
        DrawEquipmentCards(player1Army, 2);
        DrawEquipmentCards(player2Army, 2);

        currentTurn = TurnState.Player1;

        RefreshAllUnitDisplays();

        // Refresh equipment display if component exists
        EquipmentDisplay equipDisplay = GetComponent<EquipmentDisplay>();
        if (equipDisplay != null)
            equipDisplay.RefreshEquipmentDisplay(player1Army, player2Army);

        UpdatePhaseUI();
        UpdateTurnUI();

        Debug.Log("Phase " + currentPhase + " has begun!");
    }

    private void GainPlayerOrders(TurnState player, int amount)
    {
        if (player == TurnState.Player1)
        {
            player1Orders = Mathf.Min(player1Orders + amount, MAX_ORDERS);
            Debug.Log("Player 1 gained " + amount + " ORDERs. Total: " + player1Orders);
        }
        else
        {
            player2Orders = Mathf.Min(player2Orders + amount, MAX_ORDERS);
            Debug.Log("Player 2 gained " + amount + " ORDERs. Total: " + player2Orders);
        }
    }

    public bool TrySpendPlayerOrder(TurnState player, int amount = 1)
    {   
        if (player == TurnState.Player1)
        {
            if (player1Orders >= amount)
            {
                player1Orders -= amount;
                UpdateOrderUI();
                return true;
            }
        }
        else
        {
            if (player2Orders >= amount)
            {
                player2Orders -= amount;
                UpdateOrderUI();
                return true;
            }
        }

        Debug.Log("Not enough ORDERs!");
        return false;
    }

    private void RefreshUnitActions(BattleUnit[] units)
    {
        HashSet<BattleUnit> refreshedUnits =
            new HashSet<BattleUnit>();

        foreach (BattleUnit unit in units)
        {
            if (unit == null)
                continue;

            // Skip Units already processed.
            if (!refreshedUnits.Add(unit))
                continue;

            // Defeated Units receive no Actions.
            if (unit.IsDead())
            {
                unit.actionsRemaining = 0;
                continue;
            }

            unit.actionsRemaining =
                unit.unitData.actionPerPhase;
        }
    }

    private void DealAreaDamage(BattleUnit[] enemyUnits, int startRank, int endRank, int damage)
    {
        HashSet<BattleUnit> damagedUnits = new HashSet<BattleUnit>();

        for (int rank = startRank; rank <= endRank; rank++)
        {
            int index = rank - 1;

            BattleUnit target = enemyUnits[index];

            if (target == null || target.IsDead())
                continue;

            // Prevent damaging multi-rank units twice.
            if (!damagedUnits.Add(target))
                continue;

            int actualDamage = target.TakeDamage(damage);

            Debug.Log(
                target.unitData.unitName +
                " took " +
                actualDamage +
                " damage from an area attack."
            );

            // Check if target died from this attack
            if (target.IsDead())
            {
                HandleUnitDeath(target);
            }
        }
    }

    private BattleUnit[] GetEnemyUnits()
    {
        if (currentTurn == TurnState.Player1)
        {
            return player2Units;
        }

        return player1Units;
    }

    private void HandleUnitDeath(BattleUnit deadUnit)
    {
        if (deadUnit == null || !deadUnit.IsDead())
            return;

        Debug.Log(deadUnit.unitData.unitName + " has been defeated!");

        // Remove from battlefield
        RemoveDefeatedUnit(deadUnit);

        // Compact both formations
        CompactFormation(player1Units, player1Displays, player1Buttons);
        CompactFormation(player2Units, player2Displays, player2Buttons);

        // Update displays
        RefreshAllUnitDisplays();
        RefreshBattlefield();

        // Check for victory conditions
        if (CheckVictory())
        {
            // Battle is over
        }
    }

    private void RemoveDefeatedUnit(BattleUnit unit)
    {
        if (unit == null || !unit.IsDead())
            return;

        for (int i = 0; i < 4; i++)
        {
            if (player1Units[i] == unit)
            {
                player1Units[i] = null;
                if (player1Displays[i] != null)
                {
                    player1Displays[i].Clear();
                }
            }

            if (player2Units[i] == unit)
            {
                player2Units[i] = null;
                if (player2Displays[i] != null)
                {
                    player2Displays[i].Clear();
                }
            }
        }
    }

    private bool HasLivingUnits(BattleUnit[] units)
    {
        foreach (BattleUnit unit in units)
        {
            if (unit != null && !unit.IsDead())
            {
                return true;
            }
        }

        return false;
    }

    private bool CheckVictory()
    {
        bool player1Alive = HasLivingUnits(player1Units);
        bool player2Alive = HasLivingUnits(player2Units);

        if (!player1Alive && !player2Alive)
        {
            Debug.Log("Battle ended in a draw!");
            EndBattle();
            return true;
        }

        if (!player1Alive)
        {
            Debug.Log("PLAYER 2 WINS!");
            EndBattle();
            return true;
        }

        if (!player2Alive)
        {
            Debug.Log("PLAYER 1 WINS!");
            EndBattle();
            return true;
        }

        return false;
    }

    private void EndBattle()
    {
        // Disable all unit buttons
        for (int i = 0; i < 4; i++)
        {
            player1Buttons[i].gameObject.SetActive(false);
            player2Buttons[i].gameObject.SetActive(false);
        }

        ClearCombatSelection();
    }

    private void CompactFormation(BattleUnit[] units, BattleUnitDisplay[] displays, BattleUnitButton[] buttons)
    {
        // Collect all living units
        List<BattleUnit> livingUnits = new List<BattleUnit>();
        
        for (int i = 0; i < 4; i++)
        {
            if (units[i] != null && !units[i].IsDead())
            {
                livingUnits.Add(units[i]);
            }
        }

        // Clear the formation
        for (int i = 0; i < 4; i++)
        {
            units[i] = null;
            displays[i].Clear();
            buttons[i].gameObject.SetActive(false);
        }

        // Fill from the front with living units
        for (int i = 0; i < livingUnits.Count; i++)
        {
            units[i] = livingUnits[i];
            displays[i].Setup(livingUnits[i]);
            buttons[i].gameObject.SetActive(true);
            buttons[i].Setup(livingUnits[i], this, units == player1Units);
        }
    }

    // Initialize equipment decks
    private void InitializeEquipmentDecks()
    {
        // Shuffle and populate both players' equipment decks
        player1Army.equipmentDeck = new List<EquipmentData>(player1Army.selectedEquipment);
        player2Army.equipmentDeck = new List<EquipmentData>(player2Army.selectedEquipment);

        // Shuffle decks
        ShuffleList(player1Army.equipmentDeck);
        ShuffleList(player2Army.equipmentDeck);

        // Draw initial hands (2 cards each at start)
        DrawEquipmentCards(player1Army, 2);
        DrawEquipmentCards(player2Army, 2);
    }

    private void DrawEquipmentCards(PlayerArmy army, int count)
    {
        for (int i = 0; i < count && army.equipmentDeck.Count > 0; i++)
        {
            if (army.equipmentHand.Count >= 3)
                break;  // Hand is full

            army.equipmentHand.Add(army.equipmentDeck[0]);
            army.equipmentDeck.RemoveAt(0);
        }

        Debug.Log($"Drew {Mathf.Min(count, 3 - army.equipmentHand.Count)} equipment cards. Hand size: {army.equipmentHand.Count}");
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    public void ApplyEquipmentEffect(EquipmentData equipment, bool isPlayer1)
    {
        switch (equipment.equipmentName)
        {
            case "Anti-Tank Launcher":
                // Requires single target selection
                selectingTarget = true;
                selectedAction = equipment.equipmentName;
                break;

            case "Communication Relay":
                // Instant effect: gain 1 ORDER next phase
                GainPlayerOrders(isPlayer1 ? TurnState.Player1 : TurnState.Player2, 1);
                break;

            // Add more equipment implementations as needed
        }
    }

    public void ShowEquipmentDescription(EquipmentData equipment)
    {
        if (equipmentDescriptionText != null)
        {
            equipmentDescriptionText.text = $"<b>{equipment.equipmentName}</b>\n\n{equipment.description}";
        }
    }

    public BattleUnit GetSelectedFriendlyUnit()
    {
        return selectedFriendlyUnit;
    }
}