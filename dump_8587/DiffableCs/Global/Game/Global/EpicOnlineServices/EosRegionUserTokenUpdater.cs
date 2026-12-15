namespace Game.Global.EpicOnlineServices;

public class EosRegionUserTokenUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SyncTokenWithServer>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public EosRegionUserTokenUpdater <>4__this; //Field offset: 0x28
		private string <jsonWebToken>5__2; //Field offset: 0x30
		private string <productUserId>5__3; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _requestCooldown = 1; //Field offset: 0x0
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x10
	private readonly UserTimeModel _regionUserTimeModel; //Field offset: 0x18
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x20
	private readonly RoomConnectionInfo _regionUserConnectionInfo; //Field offset: 0x28
	private readonly IRoomConnection _regionRoomConnection; //Field offset: 0x30
	private readonly IFluentAnalyticsBatchProvider _analyticsProvider; //Field offset: 0x38
	private bool _isRequesting; //Field offset: 0x40
	private float _cooldownEndTime; //Field offset: 0x44

	public EosRegionUserTokenUpdater(GlobalModel globalModel, RoomConnectionInfo regionUserConnectionInfo, IRoomConnection regionRoomConnection) { }

	[AsyncStateMachine(typeof(<SyncTokenWithServer>d__11))]
	private void SyncTokenWithServer() { }

	public override void Update() { }

}

