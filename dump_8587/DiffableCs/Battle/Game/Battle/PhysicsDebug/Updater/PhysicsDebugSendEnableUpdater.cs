namespace Game.Battle.PhysicsDebug.Updater;

public class PhysicsDebugSendEnableUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendSetEnabled>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PhysicsDebugSendEnableUpdater <>4__this; //Field offset: 0x28
		public bool isEnabled; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly PhysicsDebugModel _model; //Field offset: 0x10
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnection; //Field offset: 0x20
	private bool _lastEnabledState; //Field offset: 0x28

	public PhysicsDebugSendEnableUpdater(PhysicsDebugModel model, PhysicsDebugEnabledModel physicsDebugEnabledModel, IRoomConnection roomConnection) { }

	[AsyncStateMachine(typeof(<SendSetEnabled>d__6))]
	private void SendSetEnabled(bool isEnabled) { }

	public override void Update() { }

}

