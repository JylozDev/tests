namespace Game.Global.EpicOnlineServices;

public class EosVerifyIdTokenUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <UpdateToken>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public EosVerifyIdTokenUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _requestCooldownWhenFailed = 1; //Field offset: 0x0
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly ConnectInterface _connectInterface; //Field offset: 0x18
	private readonly IEosAuthorizer _eosAuthorizer; //Field offset: 0x20
	private ulong _authExpirationNotificationId; //Field offset: 0x28
	private bool _isExpired; //Field offset: 0x30
	private bool _isInProcess; //Field offset: 0x31
	private float _cooldownEndTime; //Field offset: 0x34

	public EosVerifyIdTokenUpdater(GlobalModel globalModel, IEosAuthorizer eosAuthorizer) { }

	[CompilerGenerated]
	private ulong <AddNotifyAuthExpiration>b__9_0() { }

	private void AddNotifyAuthExpiration() { }

	private void OnAuthTokenExpired(ref AuthExpirationCallbackInfo data) { }

	public override void Update() { }

	[AsyncStateMachine(typeof(<UpdateToken>d__12))]
	private void UpdateToken() { }

}

