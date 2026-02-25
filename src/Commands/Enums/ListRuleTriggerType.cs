namespace PnP.PowerShell.Commands.Enums
{
    public enum ListRuleTriggerType
    {
        ItemCreated = 0,
        ItemDeleted = 1,
        ColumnValueSpecified = 2,
        ColumnModified = 3,
        TimeBased = 4,
        Quickstep = 5,
        LLMCondition = 6
    }
}