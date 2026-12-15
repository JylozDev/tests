namespace Game.Battle;

public class BattleNetworkQualityAnalyticsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Time", "Reason"})]
		public static Func<ValueTuple`2<Single, Int32>, Int32> <>9__23_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <AddDisconnect>b__23_0(ValueTuple<Single, Int32> disconnect) { }

	}

	private const float _disconnectsWindowSeconds = 300; //Field offset: 0x0
	private const int _disconnectsThreshold = 3; //Field offset: 0x0
	private const float _inputsWindowSeconds = 60; //Field offset: 0x0
	private const int _minWindowInputs = 50; //Field offset: 0x0
	private const float _unsentInputsThreshold = 0,1; //Field offset: 0x0
	private const float _lostInputsThreshold = 0,1; //Field offset: 0x0
	private const float _percents = 100; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly IBattleInputDataModel _battleInputDataModel; //Field offset: 0x18
	private readonly RoomConnectionInfo _battleConnectionInfo; //Field offset: 0x20
	private readonly NetworkConnectionStatusModel _networkConnectionStatusModel; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Time", "Reason"})]
	private readonly Queue<ValueTuple`2<Single, Int32>> _disconnects; //Field offset: 0x30
	private bool _wasConnected; //Field offset: 0x38
	private bool _wasSendDisconnects; //Field offset: 0x39
	private bool _wasSendInputs; //Field offset: 0x3A
	private float _inputsWindowStartTime; //Field offset: 0x3C
	private int _windowInputs; //Field offset: 0x40
	private int _windowUnsentInputs; //Field offset: 0x44
	private float _windowLostInputsSum; //Field offset: 0x48

	public BattleNetworkQualityAnalyticsUpdater(GlobalModel globalModel, IBattleInputDataModel battleInputDataModel, RoomConnectionInfo battleConnectionInfo, NetworkConnectionStatusModel networkConnectionStatusModel) { }

	private void AddDisconnect(float now, int reason) { }

	private static bool IsCausedByNetwork(int disconnectReason) { }

	private void TrySendInputs() { }

	public override void Update() { }

	private void UpdateDisconnects(float now) { }

	private void UpdateInputs(float now) { }

}

