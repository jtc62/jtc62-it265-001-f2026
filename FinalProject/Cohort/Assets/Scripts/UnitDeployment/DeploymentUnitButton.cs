using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DeploymentUnitButton : MonoBehaviour
{
    public UnitData unitData;
    private DeploymentManager deploymentManager;
    public TMP_Text buttonText;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void Setup(UnitData unit, DeploymentManager manager)
    {
        unitData = unit;

        deploymentManager = manager;

        buttonText.text = unit.unitName;

        button.onClick.AddListener(OnButtonPressed);

        UnitHover hover = GetComponent<UnitHover>();

        if (hover != null)
        {
            hover.unitData = unit;

            hover.infoPanel = FindFirstObjectByType<InfoPanelManager>();
        }
    }

    public void OnButtonPressed()
    {
        deploymentManager.SelectUnit(unitData);

        Debug.Log("Pressed: " + unitData.unitName);
    }

    public void DisableButton()
    {
        button.interactable = false;
    }

    public void EnableButton()
    {
        button.interactable = true;
    }
}