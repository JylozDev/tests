namespace Game.Start;

public class EosInitializer : IEosInitializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static LogMessageFunc <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Initialize>b__4_0(ref LogMessage message) { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<StartGameError> <>t__builder; //Field offset: 0x8
		public Options options; //Field offset: 0x10
		public EosInitializer <>4__this; //Field offset: 0x18
		public EosConfig eosConfig; //Field offset: 0x20
		private EosOptions <eosOptions>5__2; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly EosGlobalModel _model; //Field offset: 0x10
	private readonly IEosPlatformInterfaceProvider _platformInterfaceProvider; //Field offset: 0x18
	private readonly IEosAuthorizer _eosAuthorizer; //Field offset: 0x20

	public EosInitializer(EosGlobalModel model, IEosPlatformInterfaceProvider platformInterfaceProvider, IEosAuthorizer eosAuthorizer) { }

	[AsyncStateMachine(typeof(<Initialize>d__4))]
	public override IAwaiter<StartGameError> Initialize(Options options, EosConfig eosConfig) { }

}

