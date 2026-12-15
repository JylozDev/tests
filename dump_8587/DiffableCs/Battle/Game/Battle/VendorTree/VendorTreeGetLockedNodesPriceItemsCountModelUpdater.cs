namespace Game.Battle.VendorTree;

public class VendorTreeGetLockedNodesPriceItemsCountModelUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <TrySendMessage>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public VendorTreeGetLockedNodesPriceItemsCountModelUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _cooldownTime = 2; //Field offset: 0x0
	private readonly VendorTreeDialogModel _dialogModel; //Field offset: 0x10
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x18
	private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel; //Field offset: 0x20
	private readonly IRoomConnection _roomConnection; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly Dictionary<InventoryItemDescription, Int32> _serverItems; //Field offset: 0x38
	private Nullable<Boolean> _wasUnlockAvailable; //Field offset: 0x40
	private bool _isDisposed; //Field offset: 0x42
	private bool _isLoadingItems; //Field offset: 0x43
	private float _cooldown; //Field offset: 0x44

	public VendorTreeGetLockedNodesPriceItemsCountModelUpdater(BattleModel battleModel, IRoomConnection roomConnection, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__11_0() { }

	[AsyncStateMachine(typeof(<TrySendMessage>d__13))]
	private void TrySendMessage() { }

	public override void Update() { }

}

