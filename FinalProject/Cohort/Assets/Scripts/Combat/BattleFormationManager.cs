public class BattleFormationManager
{
    private BattleUnit[] units;

    public BattleFormationManager(BattleUnit[] formation)
    {
        units = formation;
    }

    public BattleUnit[] GetFormation()
    {
        return units;
    }
}