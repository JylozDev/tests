namespace Game.Battle.Suicide;

public class BattleSuicideInputModelUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendSuicideMessage>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BattleSuicideInputModelUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly IRoomConnection _roomConnection; //Field offset: 0x18
	private readonly InputActions _inputActions; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly GlobalModel _globalModel; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly SuicideLocalization _suicideLocalization; //Field offset: 0x40
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x48
	private bool _isRequested; //Field offset: 0x50

	public BattleSuicideInputModelUpdater(InputModel inputModel, IRoomConnection roomConnection, InputActions inputActions, INow now, GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, SuicideLocalization suicideLocalization, GlobalLocalizationKeys globalLocalizationKeys) { }

	[CompilerGenerated]
	private void <OnSuicide>g__DoSuicide|11_0() { }

	private void OnSuicide() { }

	[AsyncStateMachine(typeof(<SendSuicideMessage>d__12))]
	private void SendSuicideMessage() { }

	public override void Update() { }

}

