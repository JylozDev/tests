namespace Game.Battle.Entities.Plot;

public class CashLootNodeTargetActions
{
	[CompilerGenerated]
	private struct <Poop>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CashLootNodeTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly TargetAction <UseAction>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TargetAction <BuilderAction>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TargetAction <RemovePoopPileAction>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TargetAction <StealAction>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetAction <PoopAction>k__BackingField; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x40
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x48
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x50
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x58
	private readonly IRoomConnection _battleConnection; //Field offset: 0x60
	private readonly int _entityId; //Field offset: 0x68
	private bool _isPoopRequested; //Field offset: 0x6C

	public TargetAction BuilderAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction PoopAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction RemovePoopPileAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction StealAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction UseAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CashLootNodeTargetActions(GlobalModel globalModel, BattleModel battleModel, IMoneyWorkbenchModel moneyWorkbench, BattleScreenContent battleScreenContent, IRoomConnection battleConnection) { }

	[CompilerGenerated]
	public TargetAction get_BuilderAction() { }

	[CompilerGenerated]
	public TargetAction get_PoopAction() { }

	[CompilerGenerated]
	public TargetAction get_RemovePoopPileAction() { }

	[CompilerGenerated]
	public TargetAction get_StealAction() { }

	[CompilerGenerated]
	public TargetAction get_UseAction() { }

	private void Loot() { }

	private void OpenBuilder() { }

	private void OpenInventory() { }

	[AsyncStateMachine(typeof(<Poop>d__29))]
	private void Poop() { }

	private void RemovePoopPile() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void Use() { }

}

