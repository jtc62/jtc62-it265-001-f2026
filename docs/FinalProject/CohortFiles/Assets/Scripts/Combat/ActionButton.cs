using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ActionButton : MonoBehaviour
{
    public TMP_Text actionNameText;

    private BattleManager battleManager;

    private string actionName;

    public void Setup(
        string action,
        BattleManager manager)
    {
        actionName = action;

        battleManager = manager;

        actionNameText.text = action;

        GetComponent<Button>().onClick.AddListener(OnButtonPressed);
    }

    private void OnButtonPressed()
    {
        battleManager.SelectAction(actionName);
    }
}