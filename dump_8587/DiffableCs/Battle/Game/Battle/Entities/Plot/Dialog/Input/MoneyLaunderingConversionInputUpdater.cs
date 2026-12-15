namespace Game.Battle.Entities.Plot.Dialog.Input;

public class MoneyLaunderingConversionInputUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <TrySetLaunderingActive>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public bool active; //Field offset: 0x28
		public MoneyLaunderingConversionInputUpdater <>4__this; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly int _modelEntityId; //Field offset: 0x28
	private readonly CoinsAccessModel _coinsAccessModel; //Field offset: 0x30
	private readonly ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x38
	private readonly MoneyLaunderingConversionView _view; //Field offset: 0x40
	private readonly IMoneyWorkbenchModel _moneyWorkbenchModel; //Field offset: 0x48
	private readonly IRoomConnection _battleConnection; //Field offset: 0x50
	private readonly IUpdater[] _update; //Field offset: 0x58
	private bool _isRequested; //Field offset: 0x60

	public MoneyLaunderingConversionInputUpdater(int modelEntityId, CoinsAccessModel coinsAccessModel, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, MoneyLaunderingConversionView view, IMoneyWorkbenchModel moneyWorkbenchModel, IRoomConnection battleConnection) { }

	[CompilerGenerated]
	private void <.ctor>b__11_0() { }

	[CompilerGenerated]
	private void <.ctor>b__11_1() { }

	private void OnClickBtnHandler(bool active) { }

	[AsyncStateMachine(typeof(<TrySetLaunderingActive>d__14))]
	private void TrySetLaunderingActive(bool active) { }

	public override void Update() { }

}

