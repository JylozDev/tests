namespace Game.Start.ReferencesProvider;

public class LocalReferencesProvider : IReferencesProvider
{
	[CompilerGenerated]
	private struct <Provide>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, References>> <>t__builder; //Field offset: 0x8
		public LocalReferencesProvider <>4__this; //Field offset: 0x10

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly string _environment; //Field offset: 0x10

	public LocalReferencesProvider(string environment) { }

	[AsyncStateMachine(typeof(<Provide>d__2))]
	public override IAwaiter<IEither`2<StartGameError, References>> Provide(List<String> referencesUrls, string referencesHash) { }

}

