using UnityEngine;

[System.Serializable]
public class UnitAction
{
    public string actionName;
    public int actionCost = 1;           // ACTION tokens required
    public int orderCost = 0;            // ORDER tokens required
    public string description;
    public ActionType actionType;        // Single target, Area, Buff, etc.
    public int damage = 0;
    public int healing = 0;              // Amount to heal
    public int armorShred = 0;
    public int rankMin = 1;              // Target rank restrictions
    public int rankMax = 4;
    public bool ignoreArmor = false;
    public UnitType healTargetType;      // Infantry, Vehicle, Emplacement (for healing)
    public bool isHealAction = false;    // Is this a healing action?

    public enum ActionType
    {
        SingleTarget,
        AreaRanks,
        AreaAll,
        Utility,
        Heal
    }
}
