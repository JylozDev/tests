namespace Game.Battle.Inputs;

public class KeyboardSurrenderArrestingUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public KeyboardSurrenderArrestingUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly InputModel _surrenderArrestingInputModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnectionBattle; //Field offset: 0x20
	private readonly PlayerSurrenderArrestViewDescription _playerSurrenderArrestViewDescription; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private bool _isRequest; //Field offset: 0x38
	private double _holdEndTs; //Field offset: 0x40

	public KeyboardSurrenderArrestingUpdater(InputModel surrenderArrestingInputModel, PlayerSurrenderArrestViewDescription playerSurrenderArrestViewDescription, IBattleEntitiesModel battleEntitiesModel, INow now, IRoomConnection roomConnectionBattle) { }

	[AsyncStateMachine(typeof(<SendMessage>d__9))]
	private void SendMessage() { }

	public override void Update() { }

}

