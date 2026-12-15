namespace Game.Battle.Player;

public class CarSirenUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarSirenUpdater <>4__this; //Field offset: 0x28
		public CarEntityModel carEntityModel; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly InputModel _carSirenInputModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnection; //Field offset: 0x20
	private bool _isRequest; //Field offset: 0x28

	public CarSirenUpdater(InputModel carSirenInputModel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnection) { }

	[AsyncStateMachine(typeof(<SendMessage>d__6))]
	private void SendMessage(CarEntityModel carEntityModel) { }

	public override void Update() { }

}

