namespace Game.Battle.Entities.Shelving;

public class ShelvingTargetActions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CargoInventorySlotModel, Boolean> <>9__25_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <PutCargoOnShelving>b__25_0(CargoInventorySlotModel x) { }

	}

	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x18
	private readonly ShelvingsOpenModel _shelvingsOpenModel; //Field offset: 0x20
	private readonly ShelvingModel _shelvingModel; //Field offset: 0x28
	private readonly GameObject _shelvingSoundEmitter; //Field offset: 0x30
	private readonly ShelvingViewDescriptions _shelvingViewDescriptions; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x48
	private readonly DeferredOpenModel _deferredOpenModel; //Field offset: 0x50
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "Open", "TakeCargo"})]
	private readonly ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> <InteractDefault>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "Open", "TakeCargo", "Repair"})]
	private readonly ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem, TargetActionWithNotificationItem> <InteractWithRepair>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly TargetAction <PutCargoOnShelvingAction>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly TargetAction <Breach>k__BackingField; //Field offset: 0x98

	public TargetAction Breach
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "Open", "TakeCargo"})]
	public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> InteractDefault
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "Open", "TakeCargo", "Repair"})]
	public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem, TargetActionWithNotificationItem> InteractWithRepair
	{
		[CompilerGenerated]
		 get { } //Length: 22
	}

	public TargetAction PutCargoOnShelvingAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShelvingTargetActions(GlobalModel globalModel, BattleModel battleModel, ShelvingModel shelvingModel, BattleScreenContent content, GameObject shelvingSoundEmitter) { }

	private void BreachShelving() { }

	[CompilerGenerated]
	public TargetAction get_Breach() { }

	[CompilerGenerated]
	public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> get_InteractDefault() { }

	[CompilerGenerated]
	public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem, TargetActionWithNotificationItem> get_InteractWithRepair() { }

	[CompilerGenerated]
	public TargetAction get_PutCargoOnShelvingAction() { }

	private void OpenShelving() { }

	private void PutCargoOnShelving() { }

	private void RepairShelving() { }

	private void TakeCargo() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

