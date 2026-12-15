namespace Game.Start;

public class EmptyEosInitializer : IEosInitializer
{
	[CompilerGenerated]
	private struct <Initialize>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<StartGameError> <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public EmptyEosInitializer() { }

	[AsyncStateMachine(typeof(<Initialize>d__0))]
	public override IAwaiter<StartGameError> Initialize(Options options, EosConfig eosConfig) { }

}

