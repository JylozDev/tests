namespace Game.Battle.Player;

public class PingMarkerInputUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PingMarkerInputUpdater <>4__this; //Field offset: 0x28
		public PingMarkTypeDescription type; //Field offset: 0x30
		public Vector3 pos; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x10
	private readonly InputModel _pingInputModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x28
	private readonly PingMarkerCollidersModel _pingMarkerCollidersModel; //Field offset: 0x30
	private readonly IRoomConnection _roomConnection; //Field offset: 0x38
	private readonly RaycastHit[] _hitResults; //Field offset: 0x40
	private bool _isProgress; //Field offset: 0x48
	private readonly int _layerMaskRaycast; //Field offset: 0x4C

	public PingMarkerInputUpdater(BattleModel battleModel, IRoomConnection roomConnection) { }

	[AsyncStateMachine(typeof(<SendMessage>d__11))]
	private void SendMessage(PingMarkTypeDescription type, Vector3 pos) { }

	public override void Update() { }

}

