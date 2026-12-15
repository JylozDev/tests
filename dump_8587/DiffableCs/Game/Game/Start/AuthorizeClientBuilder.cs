namespace Game.Start;

public static class AuthorizeClientBuilder
{
	[CompilerGenerated]
	private struct <Build>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ITokenProvider> <>t__builder; //Field offset: 0x8
		public ViewContainer viewContainer; //Field offset: 0x20
		public IGhApiClient ghApiClient; //Field offset: 0x28
		public IScheduler scheduler; //Field offset: 0x30
		public NetworkConfig networkConfig; //Field offset: 0x38
		private Options <options>5__2; //Field offset: 0x40
		private TaskAwaiter<AuthorizationSetup> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<Build>d__0))]
	public static Task<ITokenProvider> Build(ViewContainer viewContainer, IGhApiClient ghApiClient, IScheduler scheduler, NetworkConfig networkConfig) { }

}

