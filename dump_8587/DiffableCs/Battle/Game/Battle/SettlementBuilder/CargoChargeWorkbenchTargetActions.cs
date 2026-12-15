namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchTargetActions
{
	private readonly int _entityId; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _notificationModel; //Field offset: 0x28
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TargetAction <PutCargoAction>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly List<ITargetActionItem> <InteractActionItemsList>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ITargetAction <InteractAction>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <CollectChargedCargoRewardActionItem>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <OpenInventoryActionItem>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <OpenBuilderActionItem>k__BackingField; //Field offset: 0x60

	public TargetActionWithNotificationItem CollectChargedCargoRewardActionItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction InteractAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<ITargetActionItem> InteractActionItemsList
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem OpenBuilderActionItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem OpenInventoryActionItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction PutCargoAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoChargeWorkbenchTargetActions(BattleModel battleModel, GlobalModel globalModel, CargoChargeWorkbenchModel model, CargoChargeWorkbenchViewDescription viewDescription, BattleScreenContent content) { }

	private void CollectChargedCargoReward() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_CollectChargedCargoRewardActionItem() { }

	[CompilerGenerated]
	public ITargetAction get_InteractAction() { }

	[CompilerGenerated]
	public List<ITargetActionItem> get_InteractActionItemsList() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_OpenBuilderActionItem() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_OpenInventoryActionItem() { }

	[CompilerGenerated]
	public TargetAction get_PutCargoAction() { }

	private void OpenBuilder() { }

	private void OpenInventory() { }

	private void PutCargo() { }

	private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id = 0) { }

}

