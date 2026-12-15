namespace Game.Battle;

public class ObserverRequestModelUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <ObserveRequest>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ObserverRequestModelUpdater <>4__this; //Field offset: 0x28
		public int observableEntityId; //Field offset: 0x30
		private BlockedEntitiesModel <blockedEntitiesModel>5__2; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendMessage>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ObserverRequestModelUpdater <>4__this; //Field offset: 0x28
		public int entityId; //Field offset: 0x30
		public IMessage message; //Field offset: 0x38
		private BlockedEntitiesModel <blockedEntitiesModel>5__2; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly CarTrunkDistanceOpenModel _carTrunkDistanceOpenModel; //Field offset: 0x10
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x18
	private readonly ObserverRequestModel _observerRequestModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly BattleModel _battleModel; //Field offset: 0x30
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x38
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x40
	private int _plotContainerIdToClose; //Field offset: 0x48
	private int _trunkIdToClose; //Field offset: 0x4C
	private int _storageBoxIdToClose; //Field offset: 0x50
	private bool _isRequesting; //Field offset: 0x54
	private bool _storageBoxToCloseIsBreach; //Field offset: 0x55

	public ObserverRequestModelUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnectionsBattle, IRegisterDisposable registerDisposable) { }

	[AsyncStateMachine(typeof(<ObserveRequest>d__14))]
	private void ObserveRequest(int observableEntityId) { }

	[AsyncStateMachine(typeof(<SendMessage>d__18))]
	private void SendMessage(IMessage message, int entityId) { }

	private void TryClosePlotContainer() { }

	private void TryCloseStorageBox() { }

	private void TryCloseTrunk() { }

	public override void Update() { }

}

