namespace Game.Battle.Entities.HubTrader;

public class VendorTreeTargetActions
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly VendorTreeDialogModel _vendorTreeDialogModel; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TargetAction <OpenAction>k__BackingField; //Field offset: 0x20

	public TargetAction OpenAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeTargetActions(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent) { }

	[CompilerGenerated]
	public TargetAction get_OpenAction() { }

	private void Open() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

