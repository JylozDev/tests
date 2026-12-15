namespace Game.Battle.Entities.Plot.LocationPlot.Unlock;

public class PlotUnlockBuilderTargetActions
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly int _spotIndex; //Field offset: 0x20
	private bool _isSendingMessage; //Field offset: 0x24
	[CompilerGenerated]
	private readonly TargetAction <Interact>k__BackingField; //Field offset: 0x28

	public TargetAction Interact
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotUnlockBuilderTargetActions(GlobalModel globalModel, BattleModel battleModel, int spotIndex, LocalizedString actionHint, TargetPriorityViewDescription targetActionPriority) { }

	[CompilerGenerated]
	public TargetAction get_Interact() { }

	private void InteractAction() { }

	private void UnavailableAction(LocalizedString localizedString, PersonalNotificationActionIds id = 0) { }

}

