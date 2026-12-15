namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchSlotTargetActions
{
	[CompilerGenerated]
	private struct <OpenSlot>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CargoOpenWorkbenchSlotTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly PersonalNotificationModel _notification; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x20
	private readonly InputActions _inputActions; //Field offset: 0x28
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x30
	private readonly int _slotEntityId; //Field offset: 0x38
	private readonly int _slotInventoryEntityId; //Field offset: 0x3C
	private readonly CargoOpenWorkbenchSlotModel _slot; //Field offset: 0x40
	private readonly BattleModel _battleModel; //Field offset: 0x48
	private readonly IBattleEntitiesModel _battleEntities; //Field offset: 0x50
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x58
	private readonly ObserverRequestModel _observerRequestModel; //Field offset: 0x60
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x68
	private readonly CargoOpenWorkbenchViewDescriptions _workbenchViewDescriptions; //Field offset: 0x70
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x78
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x80
	private readonly UpdaterPool _updaterPool; //Field offset: 0x88
	private bool _isRequested; //Field offset: 0x90
	private bool _isDisposed; //Field offset: 0x91
	[CompilerGenerated]
	private readonly TargetAction <Open>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly TargetAction <Take>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly TargetAction <TakeWithAttention>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly TargetAction <Loot>k__BackingField; //Field offset: 0xB0

	public TargetAction Loot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction Open
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction Take
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction TakeWithAttention
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoOpenWorkbenchSlotTargetActions(int slotEntityId, int slotInventoryEntityId, CargoOpenWorkbenchSlotModel slot, BattleModel battle, BattleScreenContent content, GlobalModel globalModel, IRoomConnection battleRoomConnection, InputActions inputActions, GlobalLocalizationKeys localizationKeys, CargoWorkbenchTypeDescription workbenchType, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__19_0() { }

	[CompilerGenerated]
	public TargetAction get_Loot() { }

	[CompilerGenerated]
	public TargetAction get_Open() { }

	[CompilerGenerated]
	public TargetAction get_Take() { }

	[CompilerGenerated]
	public TargetAction get_TakeWithAttention() { }

	private void LootInvalid(LocalizedString term, PersonalNotificationActionIds id) { }

	private void LootSlot() { }

	private void OnAttentionConfirm() { }

	[AsyncStateMachine(typeof(<OpenSlot>d__23))]
	private void OpenSlot() { }

	private void TakeSlot() { }

	private void TakeWithAttentionSlot() { }

}

