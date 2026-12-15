namespace Game.Battle.VoiceChat;

public class VoiceChatBattleDebugDeviceIdUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <ResetDeviceId>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public VoiceChatBattleDebugDeviceIdUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly EosDeviceIdAuthorizer _eosDeviceIdAuthorizer; //Field offset: 0x18
	private bool _isInProcess; //Field offset: 0x20

	public VoiceChatBattleDebugDeviceIdUpdater(EosGlobalModel eosGlobalModel) { }

	[AsyncStateMachine(typeof(<ResetDeviceId>d__5))]
	private void ResetDeviceId() { }

	public override void Update() { }

}

