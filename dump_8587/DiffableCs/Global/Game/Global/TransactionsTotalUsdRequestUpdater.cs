namespace Game.Global;

public class TransactionsTotalUsdRequestUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <Request>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public TransactionsTotalUsdRequestUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly RegionUserModel _regionUserModel; //Field offset: 0x10
	private readonly IRoomConnection _regionUserRoom; //Field offset: 0x18
	private bool _wasSend; //Field offset: 0x20

	public TransactionsTotalUsdRequestUpdater(RegionUserModel regionUserModel, IRoomConnection regionUserRoom) { }

	[AsyncStateMachine(typeof(<Request>d__5))]
	private void Request() { }

	public override void Update() { }

}

