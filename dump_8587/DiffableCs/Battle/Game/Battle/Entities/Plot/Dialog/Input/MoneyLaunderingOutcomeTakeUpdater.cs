namespace Game.Battle.Entities.Plot.Dialog.Input;

public class MoneyLaunderingOutcomeTakeUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <TrySendTransferMoneyToOwnAccount>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MoneyLaunderingOutcomeTakeUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly int _modelEntityId; //Field offset: 0x10
	private readonly CoinsAccessModel _coinsAccessModel; //Field offset: 0x18
	private readonly MoneyLaunderingOutcomeView _launderingOutcomeView; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly IRoomConnection _battleConnection; //Field offset: 0x30
	private readonly ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x38
	private bool _isRequested; //Field offset: 0x40
	private readonly IUpdater[] _update; //Field offset: 0x48

	public MoneyLaunderingOutcomeTakeUpdater(int modelEntityId, CoinsAccessModel coinsAccessModel, MoneyLaunderingOutcomeView launderingOutcomeView, GlobalUISoundModel uiSoundModel, IRoomConnection battleConnection, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel) { }

	private void TakeMoney() { }

	[AsyncStateMachine(typeof(<TrySendTransferMoneyToOwnAccount>d__11))]
	private void TrySendTransferMoneyToOwnAccount() { }

	public override void Update() { }

}

