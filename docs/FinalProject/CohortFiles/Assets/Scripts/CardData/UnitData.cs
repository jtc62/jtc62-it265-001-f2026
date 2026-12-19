using UnityEngine;
using System.Collections.Generic;

public enum UnitType
{
    Infantry,
    Vehicle,
    Emplacement
}

[CreateAssetMenu(
    fileName = "New Unit",
    menuName = "Cohort/Unit"
)]
public class UnitData : ScriptableObject
{
    [Header("Basic Info")]
    public string unitName;

    [TextArea]
    public string description;

    public Sprite portrait;

    [Header("Formation")]
    [Range(1, 3)]
    public int slotsRequired = 1;

    [Header("Unit Type")]
    public UnitType unitType;

    [Header("Stats")]
    public int maxHP = 10;

    public int actionPerPhase = 1;

    public int armor = 0;

    [Header("Actions")]
    public List<UnitAction> availableActions = new List<UnitAction>();
}