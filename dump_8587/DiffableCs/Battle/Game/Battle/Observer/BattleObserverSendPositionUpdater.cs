namespace Game.Battle.Observer;

public class BattleObserverSendPositionUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BattleObserverSendPositionUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _minSqrMagnitudeToSendMessage = 25; //Field offset: 0x0
	private readonly ObserverInputModel _observerModel; //Field offset: 0x10
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x18
	private bool _isInProgress; //Field offset: 0x20
	private Vector3 _lastPosition; //Field offset: 0x24

	public BattleObserverSendPositionUpdater(ObserverInputModel observerModel, IRoomConnection roomConnectionsBattle) { }

	[AsyncStateMachine(typeof(<SendMessage>d__7))]
	private void SendMessage() { }

	public override void Update() { }

}

