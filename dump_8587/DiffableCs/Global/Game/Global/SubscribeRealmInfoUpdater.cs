namespace Game.Global;

public class SubscribeRealmInfoUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SubscribeRealmInfoUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly IRoomConnection _regionUserConnection; //Field offset: 0x18
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x20
	private bool _isRequested; //Field offset: 0x28

	public SubscribeRealmInfoUpdater(GlobalModel globalModel, IRoomConnection regionUserConnection, RegionUserModel regionUserModel) { }

	[AsyncStateMachine(typeof(<SendMessage>d__6))]
	private void SendMessage() { }

	public override void Update() { }

}

