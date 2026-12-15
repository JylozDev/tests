namespace Game.Battle.SettlementBuilder;

public class CargoExchangeWorkbenchTargetActions
{
	[CompilerGenerated]
	private struct <>c__DisplayClass18_0
	{
		public CargoExchangeWorkbenchTargetActions <>4__this; //Field offset: 0x0
		public LocalizedString notification; //Field offset: 0x8
		public PersonalNotificationActionIds id; //Field offset: 0x10

	}

	private readonly int _entityId; //Field offset: 0x10
	private readonly CargoExchangeWorkbenchModel _cargoExchangeWorkbenchModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _notificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x30
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x38
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <PutCargo>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <OpenBuilder>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ITargetAction <PutAndBuilderActions>k__BackingField; //Field offset: 0x50

	public TargetActionWithNotificationItem OpenBuilder
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction PutAndBuilderActions
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem PutCargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangeWorkbenchTargetActions(int entityId, CargoExchangeWorkbenchViewDescription viewDescription, CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent content) { }

	[CompilerGenerated]
	private void <Unavailable>g__ShowNotification|18_0(ref <>c__DisplayClass18_0 unnamed_param_0) { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_OpenBuilder() { }

	[CompilerGenerated]
	public ITargetAction get_PutAndBuilderActions() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_PutCargo() { }

	private void OpenBuilderAction() { }

	private void PutCargoAction() { }

	private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id) { }

}

