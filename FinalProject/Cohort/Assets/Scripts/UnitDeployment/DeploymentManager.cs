using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

public class DeploymentManager : MonoBehaviour
{
    public PlayerArmy playerArmy;

    public TMP_Text[] deploymentSlots;
    private List<UnitData> deployedUnits = new List<UnitData>();

    private UnitData selectedUnit;

    public Transform availableUnitsPanel;
    public GameObject deploymentUnitButtonPrefab;

    public GameObject passDevicePanel;
    private bool deployingPlayer1 = true;

    public HorizontalLayoutGroup rankLabelLayout;
    public HorizontalLayoutGroup rankButtonLayout;
    public Button confirmDeploymentButton;

    private void Start()
    {
        playerArmy = GameManager.Instance.player1Army;

        GenerateUnitButtons();

        RefreshDeploymentUI();

        SetPlayer1Labels();

        UpdateConfirmButton();
    }

    public void SelectUnit(UnitData unit)
    {
        selectedUnit = unit;

        Debug.Log("Selected " + unit.unitName);
    }

    public void PlaceSelectedUnit(int slot)
    {
        if (selectedUnit == null)
            return;

        int size = selectedUnit.slotsRequired;

        if (slot + size > 4)
        {
            Debug.Log("Not enough room");
            return;
        }

        for (int i = 0; i < size; i++)
        {
            if (playerArmy.deployedFormation[slot + i] != null)
            {
                Debug.Log("Occupied slot");
                return;
            }
        }

        for (int i = 0; i < size; i++)
        {
            playerArmy.deployedFormation[slot + i] = selectedUnit;
        }

        deployedUnits.Add(selectedUnit);

        DisableButtonForUnit(selectedUnit);

        RefreshDeploymentUI();

        selectedUnit = null;
        UpdateConfirmButton();
    }

    private void RefreshDeploymentUI()
    {
        for (int i = 0; i < 4; i++)
        {
            if (playerArmy.deployedFormation[i] == null)
            {
                deploymentSlots[i].text = "[ ]";
            }
            else
            {
                deploymentSlots[i].text = playerArmy.deployedFormation[i].unitName;
            }
        }
    }

    private void GenerateUnitButtons()
    {
        foreach (UnitData unit in playerArmy.selectedUnits)
        {
            GameObject button =Instantiate(deploymentUnitButtonPrefab,availableUnitsPanel);

            DeploymentUnitButton unitButton =button.GetComponent<DeploymentUnitButton>();

            unitButton.Setup(unit,this);

            Debug.Log("Creating button for: " + unit.unitName);
        }
    }

    private void DisableButtonForUnit(UnitData unit)
    {
        DeploymentUnitButton[] buttons = FindObjectsByType<DeploymentUnitButton>(FindObjectsSortMode.None);

        foreach (DeploymentUnitButton button in buttons)
        {
            if (button.unitData == unit)
            {
                button.DisableButton();
                break;
            }
        }
    }

    private void EnableButtonForUnit(UnitData unit)
    {
        DeploymentUnitButton[] buttons = FindObjectsByType<DeploymentUnitButton>(FindObjectsSortMode.None);

        foreach (DeploymentUnitButton button in buttons)
        {
            if (button.unitData == unit)
            {
                button.EnableButton();
                break;
            }
        }
    }

    public void UndoLastDeployment()
    {
        if (deployedUnits.Count == 0)
            return;

        UnitData last = deployedUnits[deployedUnits.Count - 1];

        deployedUnits.RemoveAt(deployedUnits.Count - 1);

        for (int i = 0; i < 4; i++)
        {
            playerArmy.deployedFormation[i] =
                null;
        }

        foreach (UnitData unit in deployedUnits)
        {
            ReplaceUnitWithoutTracking(unit);
        }

        EnableButtonForUnit(last);

        selectedUnit = null;

        RefreshDeploymentUI();
        UpdateConfirmButton();
    }

    private void ReplaceUnitWithoutTracking(UnitData unit)
    {
        int size = unit.slotsRequired;

        for (int slot = 0; slot <= 4 - size; slot++)
        {
            bool canPlace = true;

            for (int i = 0; i < size; i++)
            {
                if (playerArmy.deployedFormation[slot + i] != null)
                {
                    canPlace = false;
                    break;
                }
            }

            if (canPlace)
            {
                for (int i = 0; i < size; i++)
                {
                    playerArmy.deployedFormation[slot + i] = unit;
                }

                return;
            }
        }
    }

    private bool CanConfirmDeployment()
    {
        return deployedUnits.Count == playerArmy.selectedUnits.Count;
    }

    public void ConfirmDeployment()
    {
        if (deployingPlayer1)
        {
            passDevicePanel.SetActive(true);

            Debug.Log(
                "Player 1 Deployment Complete");
        }
        else
        {
            Debug.Log("Player 2 Deployment Complete");

            SceneManager.LoadScene("Combat");
        }
    }

    private void UpdateConfirmButton()
    {
        confirmDeploymentButton.interactable = CanConfirmDeployment();
    }

    public void BeginPlayer2Deployment()
    {
        deployingPlayer1 = false;

        playerArmy = GameManager.Instance.player2Army;

        passDevicePanel.SetActive(false);

        ResetDeploymentUI();

        GenerateUnitButtons();

        RefreshDeploymentUI();

        SetPlayer2Labels();

        Debug.Log("Player 2 Deployment Started");
    }

    private void ResetDeploymentUI()
    {
        foreach (DeploymentUnitButton button in FindObjectsByType<DeploymentUnitButton>(FindObjectsSortMode.None))
        {
            Destroy(button.gameObject);
        }

        selectedUnit = null;
        deployedUnits.Clear();
    }

    private void SetPlayer1Labels()
    {
        rankLabelLayout.reverseArrangement = true;
        rankButtonLayout.reverseArrangement = true;
    }

    private void SetPlayer2Labels()
    {
        rankLabelLayout.reverseArrangement = false;
        rankButtonLayout.reverseArrangement = false;
    }
}