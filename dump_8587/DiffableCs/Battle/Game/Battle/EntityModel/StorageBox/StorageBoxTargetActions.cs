namespace Game.Battle.EntityModel.StorageBox;

public class StorageBoxTargetActions
{
	private readonly StorageBoxModel _storageBoxModel; //Field offset: 0x10
	private readonly ObserverRequestModel _observerRequestModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly GlobalModel _globalModel; //Field offset: 0x28
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x30
	private readonly LocationStorageDescription _locationStorageDescription; //Field offset: 0x38
	private readonly DeferredOpenModel _deferredOpenModel; //Field offset: 0x40
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "Open", "Repair"})]
	private readonly ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> <OpenAndRepair>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetAction <Open>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly TargetAction <Breach>k__BackingField; //Field offset: 0x68

	public TargetAction Breach
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction Open
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "Open", "Repair"})]
	public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> OpenAndRepair
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public StorageBoxTargetActions(StorageBoxModel storageBoxModel, BattleScreenContent battleScreenContent, ObserverRequestModel observerRequestModel, BattleModel battleModel, GlobalModel globalModel) { }

	private void BreachStorageBox() { }

	private void ExecuteOpen() { }

	[CompilerGenerated]
	public TargetAction get_Breach() { }

	[CompilerGenerated]
	public TargetAction get_Open() { }

	[CompilerGenerated]
	public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> get_OpenAndRepair() { }

	private void Repair() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

