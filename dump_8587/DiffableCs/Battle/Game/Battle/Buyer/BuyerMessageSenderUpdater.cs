namespace Game.Battle.Buyer;

public class BuyerMessageSenderUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <TrySendFinalizeSellDealMessage>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BuyerMessageSenderUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IRoomConnection _battleConnection; //Field offset: 0x10
	private readonly int _entityId; //Field offset: 0x18
	private readonly BuyerDialogUpdaterView _view; //Field offset: 0x20
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x28
	private readonly BuyerCashLootNodeEntityModel _cashLootNodeModel; //Field offset: 0x30
	private readonly BattleUISoundModel _battleUiSoundModel; //Field offset: 0x38
	private readonly IUpdater _updater; //Field offset: 0x40
	private bool _isRequested; //Field offset: 0x48

	public BuyerMessageSenderUpdater(Buyer currentInventoryModel, BattleModel battleModel, IRoomConnection battleConnection, BuyerDialogUpdaterView view, InventoryDialogModel inventoryDialogModel, InputActions inputActions, BuyerCashLootNodeEntityModel cashLootNodeModel) { }

	private void OnDeal() { }

	[AsyncStateMachine(typeof(<TrySendFinalizeSellDealMessage>d__11))]
	private void TrySendFinalizeSellDealMessage() { }

	public override void Update() { }

}

