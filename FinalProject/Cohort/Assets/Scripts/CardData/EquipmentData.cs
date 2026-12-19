using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(
    fileName = "New Equipment",
    menuName = "Cohort/Equipment"
)]
public class EquipmentData : ScriptableObject
{
    [Header("Basic Info")]
    public string equipmentName;

    [TextArea]
    public string description;

    public Sprite icon;

    [Header("Costs")]
    public int actionCost = 1;
    public int orderCost = 1;

    [Header("Effect")]
    public int damage = 0;
    public int armorShred = 0;
    public bool ignoreArmor = false;
    public int healing = 0;

    [Header("Targeting")]
    public EquipmentTargetType targetType;  // SingleTarget, Adjacent, All, etc.
    public int rankMin = 1;
    public int rankMax = 4;

    [Header("Restrictions")]
    public List<UnitType> allowedUnitTypes = new List<UnitType>();  // Multiple types
    public bool hasUnitRestriction = false;

    public enum EquipmentTargetType
    {
        SingleTarget,
        AdjacentRanks,      // Hits 2 adjacent ranks (e.g., Frag Grenade)
        AllRanks,           // Hits all units
        FriendlyRank,       // Targets friendly rank (e.g., Smoke Screen)
        None                // No targeting required (e.g., Communication Relay)
    }
}