using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ArmyBuilderManager : MonoBehaviour
{
    public PlayerArmy player1Army;
    public PlayerArmy player2Army;
    private PlayerArmy currentArmy;

    public TMP_Text[] formationSlots;
    public TMP_Text[] equipmentSlots;
    public UnitButton[] unitButtons;
    public EquipmentButton[] equipmentButtons;

    public Button confirmButton;
    public GameObject passDevicePanel;

    private bool buildingPlayer1 = true;

    private void Start()
    {
        currentArmy = player1Army;

        RefreshFormationUI();
        RefreshEquipmentUI();
        UpdateConfirmButton();
    }

    public bool SelectUnit(UnitData unit)
    {
        if (currentArmy.selectedUnits.Contains(unit))
        {
            Debug.Log("Unit already selected.");
            return false;
        }

        if (PlaceUnit(unit))
        {
            currentArmy.selectedUnits.Add(unit);

            UpdateConfirmButton();

            return true;
        }

        return false;
    }

    public bool SelectEquipment(EquipmentData equipment)
    {
        if (currentArmy.selectedEquipment.Contains(equipment))
        {
            Debug.Log("Equipment already selected.");
            return false;
        }

        if (currentArmy.selectedEquipment.Count >= 6)
        {
            Debug.Log("Equipment limit reached.");
            return false;
        }

        currentArmy.selectedEquipment.Add(equipment);

        RefreshEquipmentUI();
        UpdateConfirmButton();

        Debug.Log(equipment.equipmentName + " selected.");

        PrintEquipment();

        return true;
    }

    private bool PlaceUnit(UnitData unit)
    {
        int required = unit.slotsRequired;

        int startIndex = FindFirstOpenSlot();

        if (startIndex == -1)
        {
            Debug.Log("Formation Full");
            return false;
        }

        if (startIndex + required > 4)
        {
            Debug.Log("Not enough room");
            return false;
        }

        for (int i = 0; i < required; i++)
        {
            currentArmy.formation[startIndex + i] = unit;
        }

        PrintFormation();
        PrintEquipment();
        RefreshFormationUI();
        RefreshEquipmentUI();
        UpdateConfirmButton();

        return true;
    }

    private int FindFirstOpenSlot()
    {
        for (int i = 0; i < 4; i++)
        {
            if (currentArmy.formation[i] == null)
                return i;
        }

        return -1;
    }

    private void RefreshFormationUI()
    {
        for (int i = 0; i < 4; i++)
        {
            if (currentArmy.formation[i] == null)
            {
                formationSlots[i].text = "[ ]";
            }
            else
            {
                formationSlots[i].text = currentArmy.formation[i].unitName;
            }
        }
    }

    private void RefreshEquipmentUI()
    {
        for (int i = 0; i < equipmentSlots.Length; i++)
        {
            if (i < currentArmy.selectedEquipment.Count)
            {
                equipmentSlots[i].text =
                    currentArmy.selectedEquipment[i].equipmentName;
            }
            else
            {
                equipmentSlots[i].text = "[ ]";
            }
        }
    }

    private void PrintFormation()
    {
        string output = "";

        foreach (UnitData unit in currentArmy.formation)
        {
            output += unit == null
                ? "[ ]"
                : "[" + unit.unitName + "]";
        }

        Debug.Log(output);
    }

    private void PrintEquipment()
    {
        string output = "";

        foreach (EquipmentData equipment
            in currentArmy.selectedEquipment)
        {
            output +=
                equipment.equipmentName + ", ";
        }

        Debug.Log(output);
    }

    public void RemoveLastUnit()
    {
        if (currentArmy.selectedUnits.Count == 0)
        {
            Debug.Log("No units to remove.");
            return;
        }

        UnitData last =
            currentArmy.selectedUnits[
                currentArmy.selectedUnits.Count - 1
            ];

        currentArmy.selectedUnits.RemoveAt(
            currentArmy.selectedUnits.Count - 1
        );

        for (int i = 0; i < 4; i++)
        {
            currentArmy.formation[i] = null;
        }

        foreach (UnitData unit in currentArmy.selectedUnits)
        {
            PlaceUnitWithoutTracking(unit);
        }

        RefreshFormationUI();
        PrintFormation();
        UpdateConfirmButton();

        Debug.Log(last.unitName + " removed.");

        foreach (UnitButton button in unitButtons)
        {
            if (button.unitData == last)
            {
                button.EnableButton();
                break;
            }
        }
    }

    private void PlaceUnitWithoutTracking(UnitData unit)
    {
        int required = unit.slotsRequired;

        int startIndex = FindFirstOpenSlot();

        for (int i = 0; i < required; i++)
        {
            currentArmy.formation[startIndex + i] = unit;
        }
    }

    public void RemoveLastEquipment()
    {
        if (currentArmy.selectedEquipment.Count == 0)
        {
            Debug.Log("No equipment to remove.");
            return;
        }

        EquipmentData last = currentArmy.selectedEquipment[currentArmy.selectedEquipment.Count - 1];

        currentArmy.selectedEquipment.RemoveAt(currentArmy.selectedEquipment.Count - 1);

        RefreshEquipmentUI();
        UpdateConfirmButton();

        Debug.Log(last.equipmentName + " removed.");

        foreach (EquipmentButton button in equipmentButtons)
        {
            if (button.equipmentData == last)
            {
                button.EnableButton();
                break;
            }
        }
    }

    private bool CanConfirmArmy()
    {
        bool validUnits = currentArmy.UsedSlots() == 4;

        bool validEquipment = currentArmy.selectedEquipment.Count == 6;

        return validUnits && validEquipment;
    }

    private void UpdateConfirmButton()
    {
        confirmButton.interactable = CanConfirmArmy();
    }

    public void ConfirmArmy()
    {
        if (buildingPlayer1)
        {
            passDevicePanel.SetActive(true);

            Debug.Log("Player 1 Ready");
        }
        else
        {
            Debug.Log("Player 2 Ready");

            SceneManager.LoadScene("UnitDeployment");
        }
    }

    public void BeginPlayer2Draft()
    {
        buildingPlayer1 = false;

        currentArmy = player2Army;

        passDevicePanel.SetActive(false);

        ResetDraftUI();

        Debug.Log("Player 2 Draft Started.");
    }

    private void ResetDraftUI()
    {
        RefreshFormationUI();

        RefreshEquipmentUI();

        UpdateConfirmButton();

        foreach (UnitButton button in unitButtons)
        {
            button.EnableButton();
        }

        foreach (EquipmentButton button in equipmentButtons)
        {
            button.EnableButton();
        }
    }
}