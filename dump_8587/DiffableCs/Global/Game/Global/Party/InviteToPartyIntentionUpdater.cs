namespace Game.Global.Party;

public class InviteToPartyIntentionUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <InviteToParty>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public InviteToPartyIntentionUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly InviteToPartyIntentionModel _inviteToPartyIntentionModel; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly PartyManagerDialogModel _partyManagerDialogModel; //Field offset: 0x20
	private readonly IRoomConnection _roomConnectionsRegionUser; //Field offset: 0x28
	private readonly GlobalUISoundModel _globalModelUISoundModel; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly PartyLocalization _partyLocalization; //Field offset: 0x40
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x48
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x50
	private readonly IDelayedResponsesModel _delayedResponsesModel; //Field offset: 0x58
	private bool _haveIntention; //Field offset: 0x60

	public InviteToPartyIntentionUpdater(GlobalModel globalModel, InviteToPartyIntentionModel inviteToPartyIntentionModel, PartyManagerDialogModel partyManagerDialogModel, IRoomConnection roomConnectionsRegionUser, PartyLocalization partyLocalization) { }

	[AsyncStateMachine(typeof(<InviteToParty>d__13))]
	private void InviteToParty() { }

	private void Notify(LocalizedString localizedString) { }

	private void ParseResponse(string value) { }

	public override void Update() { }

}

