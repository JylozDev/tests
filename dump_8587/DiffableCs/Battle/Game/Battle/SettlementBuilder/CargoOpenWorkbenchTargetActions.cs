namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchTargetActions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public CargoOpenWorkbenchTargetActions <>4__this; //Field offset: 0x10
		public LocalizedString notification; //Field offset: 0x18
		public PersonalNotificationActionIds id; //Field offset: 0x20

		public <>c__DisplayClass13_0() { }

		internal void <Unavailable>g__ShowNotification|0() { }

	}

	private readonly int _entityId; //Field offset: 0x10
	private readonly CargoOpenWorkbenchModel _cargoOpenWorkbenchModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _notificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x30
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x38
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x40
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "PutCargo", "OpenBuilder"})]
	private readonly ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> <Interact>k__BackingField; //Field offset: 0x48

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "PutCargo", "OpenBuilder"})]
	public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> Interact
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public CargoOpenWorkbenchTargetActions(int entityId, CargoOpenWorkbenchViewDescription viewDescription, CargoOpenWorkbenchModel cargoOpenWorkbenchModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent content) { }

	[CompilerGenerated]
	public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> get_Interact() { }

	private void OpenBuilder() { }

	private void PutCargoOnWorkbench() { }

	private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id = 0) { }

}

