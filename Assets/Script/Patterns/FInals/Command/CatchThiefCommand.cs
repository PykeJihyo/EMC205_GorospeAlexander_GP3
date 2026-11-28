public class CatchThiefCommand : ICommand
{
    private readonly Thief thief;

    public CatchThiefCommand(Thief thief)
    {
        this.thief = thief;
    }

    public void Execute()
    {
        if (!(thief.CurrentState is ThiefFleeState)) return;

        GameManager.Instance.inventory.ReturnStolen(thief.GiveBackShape()); // stats and popup react through ThiefCaught

        thief.Say("Busted...");
        thief.LeaveShop();
    }
}