namespace Game.Battle.Inputs.Updaters;

public class OfferBribeInputUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendOfferBribeMessage>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public OfferBribeInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly InputModel _offerBribeInput; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnectionBattle; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly BribeLocalization _bribeLocalization; //Field offset: 0x30
	private bool _isSendingMessage; //Field offset: 0x38

	public OfferBribeInputUpdater(InputModel offerBribeInput, IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnectionBattle, PersonalNotificationModel personalNotificationModel, BribeLocalization bribeLocalization) { }

	[AsyncStateMachine(typeof(<SendOfferBribeMessage>d__9))]
	private void SendOfferBribeMessage() { }

	private void TryOfferBribe(BattleCharacterModel model) { }

	public override void Update() { }

}

