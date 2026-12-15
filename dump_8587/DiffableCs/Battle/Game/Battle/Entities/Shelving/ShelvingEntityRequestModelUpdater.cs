namespace Game.Battle.Entities.Shelving;

public class ShelvingEntityRequestModelUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendOpenShelving>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ShelvingEntityRequestModelUpdater <>4__this; //Field offset: 0x28
		public int entityId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ShelvingsOpenModel _shelvingsOpenModel; //Field offset: 0x10
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x28
	private readonly BattleModel _battleModel; //Field offset: 0x30
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x38
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x40
	private int _shelvingIdToClose; //Field offset: 0x48

	public ShelvingEntityRequestModelUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnectionsBattle, IRegisterDisposable registerDisposable) { }

	private void SendCloseShelving(int entityId) { }

	[AsyncStateMachine(typeof(<SendOpenShelving>d__11))]
	private void SendOpenShelving(int entityId) { }

	private void TryCloseShelving() { }

	private void TryOpenShelving() { }

	public override void Update() { }

}

