namespace Game.Network;

public class SendPlatformUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SetPlatform>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SendPlatformUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const long _cooldown = 1000; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly IRoomConnection _regionUserRoomConnection; //Field offset: 0x18
	private readonly RoomConnectionInfo _regionUserConnectionInfo; //Field offset: 0x20
	private readonly PlatformDescription _targetPlatform; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private bool _isRequesting; //Field offset: 0x38
	private long _cooldownEndTs; //Field offset: 0x40

	public SendPlatformUpdater(GlobalModel globalModel, IRoomConnection regionUserRoomConnection, RoomConnectionInfo regionUserConnectionInfo) { }

	private bool IsRealmLifetimeEnded(long now, RegionUserRealmModel realmModel) { }

	[AsyncStateMachine(typeof(<SetPlatform>d__11))]
	private void SetPlatform() { }

	public override void Update() { }

}

