namespace Game.Battle.Entities.Vehicles.Updaters;

public class ScopesLoadingUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ILoadedContent, Boolean> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <LoadContent>b__6_0(ILoadedContent x) { }

	}

	[CompilerGenerated]
	private struct <LoadContent>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ILoadedContentScope viewDescription; //Field offset: 0x28
		public ScopesLoadingUpdater <>4__this; //Field offset: 0x30
		private ILoadedContent[] <contentToLoad>5__2; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnloadContent>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ILoadedContentScope viewDescription; //Field offset: 0x28
		public bool isLastConsumer; //Field offset: 0x30
		public ScopesLoadingUpdater <>4__this; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ScopesLoadingModel _model; //Field offset: 0x10
	private readonly Dictionary<ILoadedContentScope, Int32> _scopeRefCounts; //Field offset: 0x18
	private int _countLoading; //Field offset: 0x20

	public ScopesLoadingUpdater(ScopesLoadingModel model) { }

	[AsyncStateMachine(typeof(<LoadContent>d__6))]
	private void LoadContent(ILoadedContentScope viewDescription) { }

	[AsyncStateMachine(typeof(<UnloadContent>d__5))]
	private void UnloadContent(ILoadedContentScope viewDescription, bool isLastConsumer) { }

	public override void Update() { }

}

