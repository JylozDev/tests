namespace Game.Realm.BuySettlement;

public class BuySettlementModelUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, IValue>, String> <>9__10_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, IValue>, Int32> <>9__10_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <SendMessage>b__10_0(KeyValuePair<String, IValue> item) { }

		internal int <SendMessage>b__10_1(KeyValuePair<String, IValue> item) { }

	}

	[CompilerGenerated]
	private struct <SendMessage>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BuySettlementModelUpdater <>4__this; //Field offset: 0x28
		private TierDescription <tier>5__2; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly BuySettlementDialogModel _model; //Field offset: 0x10
	private readonly IRoomConnection _regionUserConnection; //Field offset: 0x18
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x20
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x28
	private readonly GlobalModel _globalModel; //Field offset: 0x30
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x38
	private bool _isInProgress; //Field offset: 0x40
	private bool _isInitialized; //Field offset: 0x41

	public BuySettlementModelUpdater(BuySettlementDialogModel model, IRoomConnections roomConnections, GlobalModel globalModel, NetworkStatusModel networkStatusModel, GlobalLocalizationKeys localizationKeys) { }

	[AsyncStateMachine(typeof(<SendMessage>d__10))]
	private void SendMessage() { }

	public override void Update() { }

}

