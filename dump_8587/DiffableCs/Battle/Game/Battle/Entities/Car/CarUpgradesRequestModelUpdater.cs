namespace Game.Battle.Entities.Car;

public class CarUpgradesRequestModelUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendOpenHoodFlag>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarUpgradesRequestModelUpdater <>4__this; //Field offset: 0x28
		public int entityId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendOpenPlotHoodFlag>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarUpgradesRequestModelUpdater <>4__this; //Field offset: 0x28
		public int entityId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendOpenPlotTrunkFlag>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public int vehicleId; //Field offset: 0x28
		public CarUpgradesRequestModelUpdater <>4__this; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendOpenPlotUndercarriageFlag>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarUpgradesRequestModelUpdater <>4__this; //Field offset: 0x28
		public int entityId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendOpenTrunkFlag>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public int vehicleId; //Field offset: 0x28
		public CarUpgradesRequestModelUpdater <>4__this; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendOpenUndercarriageFlag>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarUpgradesRequestModelUpdater <>4__this; //Field offset: 0x28
		public int entityId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly CarUpgradesHolderOpenModel _carUpgradesHolderOpenModel; //Field offset: 0x10
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x28
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x30
	private int _carUpgradesHolderIdToClose; //Field offset: 0x38
	private bool _isCarUpgradesHoldersPlotCar; //Field offset: 0x3C

	public CarUpgradesRequestModelUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnectionsBattle, IRegisterDisposable registerDisposable) { }

	private void SendCloseHoodFlag(int entityId) { }

	private void SendClosePlotHoodFlag(int entityId) { }

	private void SendClosePlotTrunkFlag(int entityId) { }

	private void SendClosePlotUndercarriageFlag(int entityId) { }

	private void SendCloseTrunkFlag(int entityId) { }

	private void SendCloseUndercarriageFlag(int entityId) { }

	[AsyncStateMachine(typeof(<SendOpenHoodFlag>d__11))]
	private void SendOpenHoodFlag(int entityId) { }

	[AsyncStateMachine(typeof(<SendOpenPlotHoodFlag>d__12))]
	private void SendOpenPlotHoodFlag(int entityId) { }

	[AsyncStateMachine(typeof(<SendOpenPlotTrunkFlag>d__23))]
	private void SendOpenPlotTrunkFlag(int vehicleId) { }

	[AsyncStateMachine(typeof(<SendOpenPlotUndercarriageFlag>d__18))]
	private void SendOpenPlotUndercarriageFlag(int entityId) { }

	[AsyncStateMachine(typeof(<SendOpenTrunkFlag>d__24))]
	private void SendOpenTrunkFlag(int vehicleId) { }

	[AsyncStateMachine(typeof(<SendOpenUndercarriageFlag>d__17))]
	private void SendOpenUndercarriageFlag(int entityId) { }

	private void TryCloseHood() { }

	private void TryCloseTrunk() { }

	private void TryCloseUndercarriage() { }

	private void TryOpenHood(bool isPlot) { }

	private void TryOpenTrunk(bool isPlot) { }

	private void TryOpenUndercarriage(bool isPlot) { }

	public override void Update() { }

}

