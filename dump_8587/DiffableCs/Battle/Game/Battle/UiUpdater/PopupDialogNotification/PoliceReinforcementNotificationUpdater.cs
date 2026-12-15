namespace Game.Battle.UiUpdater.PopupDialogNotification;

public class PoliceReinforcementNotificationUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PoliceReinforcementNotificationUpdater <>4__this; //Field offset: 0x28
		public PartyReadyCheckStatusDescription status; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly SocialModel _socialModel; //Field offset: 0x18
	private readonly PopupNotificationsModel _popupNotificationsModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly PopupNotificationKeys _popupNotificationKeys; //Field offset: 0x38
	private readonly IRoomConnection _roomConnection; //Field offset: 0x40
	private PoliceReinforcement _model; //Field offset: 0x48
	private long _endTs; //Field offset: 0x50
	private bool _isAutoApplied; //Field offset: 0x58
	private bool _isProgress; //Field offset: 0x59

	public PoliceReinforcementNotificationUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, INow now, PopupNotificationKeys popupNotificationKeys, IRoomConnection roomConnection, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	private bool IsAvailable(out long endTs) { }

	private void OnAccept() { }

	private void OnDecline() { }

	private void RemoveNotification() { }

	[AsyncStateMachine(typeof(<SendMessage>d__20))]
	private void SendMessage(PartyReadyCheckStatusDescription status) { }

	private void TryAddNotification(long endTs) { }

	private void TryRemoveNotification(long endTs) { }

	public override void Update() { }

}

