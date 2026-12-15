namespace Game.Battle.Inputs;

public class TouchForceKnockoutEndUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public TouchForceKnockoutEndUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly InputModel _forceKnockoutEndInputModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnectionBattle; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private bool _isRequest; //Field offset: 0x30
	private double _holdEndTs; //Field offset: 0x38

	public TouchForceKnockoutEndUpdater(InputModel forceKnockoutEndInputModel, IBattleEntitiesModel battleEntitiesModel, INow now, IRoomConnection roomConnectionBattle) { }

	[AsyncStateMachine(typeof(<SendMessage>d__8))]
	private void SendMessage() { }

	public override void Update() { }

}

