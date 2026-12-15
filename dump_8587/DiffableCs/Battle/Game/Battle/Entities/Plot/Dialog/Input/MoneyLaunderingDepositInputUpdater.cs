namespace Game.Battle.Entities.Plot.Dialog.Input;

public class MoneyLaunderingDepositInputUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public MoneyLaunderingDepositInputUpdater <>4__this; //Field offset: 0x10
		public int step; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal void <.ctor>b__0() { }

		internal void <.ctor>b__1() { }

	}

	[CompilerGenerated]
	private struct <TakeDirtyCash>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MoneyLaunderingDepositInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly MoneyLaunderingDepositView _view; //Field offset: 0x10
	private readonly ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x18
	private readonly int _modelEntityId; //Field offset: 0x20
	private readonly IRoomConnection _battleConnection; //Field offset: 0x28
	private readonly GlobalUISoundModel _globalUiSoundModel; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x40
	private readonly IUpdater[] _update; //Field offset: 0x48
	private bool _isRequested; //Field offset: 0x50

	public MoneyLaunderingDepositInputUpdater(MoneyLaunderingDepositView view, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, int takeCashStep, int modelEntityId, IRoomConnection battleConnection, GlobalModel globalModel, GlobalScreenContent globalScreenContent) { }

	private void ChangeValue(int delta) { }

	private void OnChangeValueButtonClickHandler(int delta) { }

	private void OnTakeButtonClickHandler() { }

	[AsyncStateMachine(typeof(<TakeDirtyCash>d__14))]
	private void TakeDirtyCash() { }

	public override void Update() { }

}

