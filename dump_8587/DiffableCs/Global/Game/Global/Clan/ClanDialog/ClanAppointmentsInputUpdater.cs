namespace Game.Global.Clan.ClanDialog;

public class ClanAppointmentsInputUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public ClanAppointmentsInputUpdater <>4__this; //Field offset: 0x10
		public ProtectionContext protectionContext; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal void <OnClickShowdownEnter>g__ConfirmEnter|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public ClanAppointmentsInputUpdater <>4__this; //Field offset: 0x10
		public ProtectionContext protectionContext; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		internal void <OnClickBetCancel>b__0() { }

	}

	[CompilerGenerated]
	private struct <Enter>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanAppointmentsInputUpdater <>4__this; //Field offset: 0x28
		public ProtectionContext protectionContext; //Field offset: 0x30
		private Message <message>5__2; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnCancelBet>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanAppointmentsInputUpdater <>4__this; //Field offset: 0x28
		public ProtectionContext protectionContext; //Field offset: 0x30
		private Message <message>5__2; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x20
	private readonly IRoomConnections _roomConnections; //Field offset: 0x28
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x30
	private readonly PartyLocalization _partyLocalization; //Field offset: 0x38
	private readonly Func<Boolean> _hasActiveVehicle; //Field offset: 0x40
	private readonly InputActions _inputActions; //Field offset: 0x48
	private readonly IUpdater _updater; //Field offset: 0x50
	private bool _inProgress; //Field offset: 0x58

	public ClanAppointmentsInputUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, ClanDialogModel dialogModel, ClickableItemsModel<ProtectionContext> showdownsClickableModel, ClickableItemsModel<ProtectionContext> betsClickableModel, IRoomConnections roomConnections, Func<Boolean> hasActiveVehicle, InputActions inputActions) { }

	[AsyncStateMachine(typeof(<Enter>d__12))]
	private void Enter(ProtectionContext protectionContext) { }

	[AsyncStateMachine(typeof(<OnCancelBet>d__14))]
	private void OnCancelBet(ProtectionContext protectionContext) { }

	private void OnClickBetCancel(ProtectionContext protectionContext) { }

	private void OnClickShowdownEnter(ProtectionContext protectionContext) { }

	public override void Update() { }

}

