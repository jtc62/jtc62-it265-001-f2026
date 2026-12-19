using UnityEngine;

public class BattleUnit
{
    public UnitData unitData;

    public int currentHP;
    public int currentArmor;
    public int actionsRemaining;
    public int orderRemaining;

    private const int MAX_ORDERS = 6;

    public BattleUnit(UnitData data)
    {
        unitData = data;

        currentHP = data.maxHP;
        currentArmor = data.armor;
        actionsRemaining = data.actionPerPhase;
        orderRemaining = 0;
    }

    public bool CanAct()
    {
        return currentHP > 0 && actionsRemaining > 0;
    }

    public int TakeDamage(int damage, bool ignoreArmor = false)
    {
        if (currentHP <= 0 || damage <= 0)
            return 0;

        int finalDamage;

        if (ignoreArmor)
        {
            finalDamage = damage;
        }
        else
        {
            finalDamage = Mathf.Max(
                1,
                damage - currentArmor
            );
        }

        int actualDamage = Mathf.Min(finalDamage, currentHP);

        currentHP = Mathf.Max(
            0,
            currentHP - finalDamage
        );

        return actualDamage;
    }

    public void ShredArmor(int amount)
    {
        if (amount <= 0)
            return;

        currentArmor = Mathf.Max(
            0,
            currentArmor - amount
        );
    }

    public bool TrySpendOrder(int amount = 1)
    {
        if (orderRemaining >= amount)
        {
            orderRemaining -= amount;
            return true;
        }

        return false;
    }

    public void AddOrder(int amount)
    {
        if (amount <= 0)
            return;

        orderRemaining = Mathf.Min(
            orderRemaining + amount,
            MAX_ORDERS
        );
    }

    public bool IsDead()
    {
        return currentHP <= 0;
    }

    public int Heal(int amount)
    {
        if (amount <= 0 || currentHP >= unitData.maxHP)
            return 0;

        int oldHP = currentHP;
        currentHP = Mathf.Min(currentHP + amount, unitData.maxHP);
        
        int actualHealing = currentHP - oldHP;
        
        return actualHealing;
    }
}