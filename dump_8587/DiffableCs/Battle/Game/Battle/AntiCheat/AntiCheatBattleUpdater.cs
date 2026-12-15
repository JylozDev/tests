namespace Game.Battle.AntiCheat;

public class AntiCheatBattleUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public AntiCheatClientInterface antiCheatClientInterface; //Field offset: 0x10
		public AntiCheatBattleUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal ulong <BeginSession>b__0() { }

	}

	[CompilerGenerated]
	private struct <SendMessageToServer>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public AntiCheatBattleUpdater <>4__this; //Field offset: 0x28
		public Byte[] data; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x18
	private readonly EosAntiCheatModel _antiCheatModel; //Field offset: 0x20
	private ulong _messageToServerNotificationId; //Field offset: 0x28

	public AntiCheatBattleUpdater(EosGlobalModel eosGlobalModel, IRoomConnection battleRoomConnection, IRegisterDisposable registerDisposable) { }

	private void BeginSession() { }

	private void EndSession() { }

	private void OnMessageToServer(ref OnMessageToServerCallbackInfo data) { }

	private void ReceiveMessageFromServer(Byte[] data) { }

	private void ResolveMessagesFromServer() { }

	[AsyncStateMachine(typeof(<SendMessageToServer>d__9))]
	private void SendMessageToServer(Byte[] data) { }

	public override void Update() { }

}

