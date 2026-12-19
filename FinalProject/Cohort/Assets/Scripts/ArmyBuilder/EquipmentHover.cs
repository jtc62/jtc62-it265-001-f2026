using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentHover :
    MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public EquipmentData equipmentData;

    public InfoPanelManager infoPanel;

    public void OnPointerEnter(
        PointerEventData eventData)
    {
        infoPanel.DisplayEquipment(
            equipmentData);
    }

    public void OnPointerExit(
        PointerEventData eventData)
    {
        infoPanel.ClearPanel();
    }
}