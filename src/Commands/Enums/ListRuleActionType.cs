namespace PnP.PowerShell.Commands.Enums
{
    public enum ListRuleActionType
    {
        None = 0, // 0 indicates a rule rather than a quick step
        ExecuteFlow = 10001,
        SetValue = 10002,
        ComposeEmail = 10003,
        ComposeTeamsMessage = 10004,
        CreateApprovalRequest = 10005,
        ExecuteFlowForList = 10006,
        CopyQuickStepAction = 10007,
        MoveQuickStepAction = 10008,
        TranslateQuickStepAction = 10009,
        AskKnowledgeAgent = 10010,
        AskKnowledgeAgentForList = 10011,
        SetDefaultApprovers = 20001
    }
}