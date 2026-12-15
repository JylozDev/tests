namespace Game.Battle.CurrencyExchange;

public class CurrencyExchangeDialogModelUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <RequestInfo>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CurrencyExchangeDialogModelUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly CurrencyExchangeDialogModel _dialogModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly IRoomConnections _roomConnections; //Field offset: 0x20
	private readonly ISetNow _now; //Field offset: 0x28
	private bool _isRequesting; //Field offset: 0x30
	private bool _isDisposed; //Field offset: 0x31

	public CurrencyExchangeDialogModelUpdater(BattleModel battleModel, IRoomConnections roomConnections, ISetNow now, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	[AsyncStateMachine(typeof(<RequestInfo>d__10))]
	private void RequestInfo() { }

	public override void Update() { }

	private void UpdateAmounts() { }

	private void UpdateAvailability() { }

}

