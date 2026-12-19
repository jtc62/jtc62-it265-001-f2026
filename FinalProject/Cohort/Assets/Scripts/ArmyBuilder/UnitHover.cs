using UnityEngine;
using UnityEngine.EventSystems;

public class UnitHover :
    MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public UnitData unitData;

    public InfoPanelManager infoPanel;

    public void OnPointerEnter(PointerEventData eventData)
    {
        infoPanel.DisplayUnit(
            unitData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        infoPanel.ClearPanel();
    }
}