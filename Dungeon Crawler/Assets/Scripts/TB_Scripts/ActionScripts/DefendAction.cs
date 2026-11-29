using UnityEngine;

public class DefendAction : BaseAction
{
    public DefendAction(string actionName, string desc) :base(actionName, desc)
    {
        //Don't really need more since this is a one off
    }

    public override void Execute(BaseChar user, BaseChar target)
    {
        base.Execute(user, target);

        //TODO: Halve damage recieved for rest of turn
        user.isBlocking = true;

    }
}
