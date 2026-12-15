namespace Epic.OnlineServices.Authorization;

public class EosDeviceIdAuthorizer : IEosAuthorizer
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public int authorizationRetries; //Field offset: 0x10
		public EosDeviceIdAuthorizer <>4__this; //Field offset: 0x18
		public ConnectInterface connectInterface; //Field offset: 0x20

		public <>c__DisplayClass3_0() { }

		internal IAwaiter<IEither`2<String, IdToken>> <Login>b__0() { }

		internal bool <Login>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Awaiter<IEither`2<String, Result>> deleteAwaiter; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal void <DeleteDeviceId>b__0(ref DeleteDeviceIdCallbackInfo data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public Awaiter<IEither`2<String, Result>> createDeviceIdAwaiter; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal void <Authorize>b__0(ref CreateDeviceIdCallbackInfo data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public ConnectInterface connectInterface; //Field offset: 0x10
		public Awaiter<IEither`2<String, IdToken>> awaiter; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <LoginWithDeviceId>b__0(ref LoginCallbackInfo loginData) { }

	}

	[CompilerGenerated]
	private struct <Authorize>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<String, IdToken>> <>t__builder; //Field offset: 0x8
		public ConnectInterface connectInterface; //Field offset: 0x10
		public EosDeviceIdAuthorizer <>4__this; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Login>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<String, IdToken>> <>t__builder; //Field offset: 0x8
		public EosDeviceIdAuthorizer <>4__this; //Field offset: 0x10
		public ConnectInterface connectInterface; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoginAttempt>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<String, IdToken>> <>t__builder; //Field offset: 0x8
		public bool isLastAttempt; //Field offset: 0x10
		public EosDeviceIdAuthorizer <>4__this; //Field offset: 0x18
		public ConnectInterface connectInterface; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _maxAuthorizationRetries = 5; //Field offset: 0x0
	private readonly bool _useMultipleAuthorizationSetups; //Field offset: 0x10

	public EosDeviceIdAuthorizer(bool useMultipleAuthorizationSetups) { }

	[AsyncStateMachine(typeof(<Authorize>d__6))]
	private IAwaiter<IEither`2<String, IdToken>> Authorize(ConnectInterface connectInterface) { }

	private IAwaiter<IEither`2<String, Result>> DeleteDeviceId(ConnectInterface connectInterface) { }

	private static string GetDeviceName() { }

	private static string GetPlayerDeviceName() { }

	[AsyncStateMachine(typeof(<Login>d__3))]
	public override IAwaiter<IEither`2<String, IdToken>> Login(ConnectInterface connectInterface) { }

	[AsyncStateMachine(typeof(<LoginAttempt>d__4))]
	private IAwaiter<IEither`2<String, IdToken>> LoginAttempt(ConnectInterface connectInterface, bool isLastAttempt) { }

	private IAwaiter<IEither`2<String, IdToken>> LoginWithDeviceId(ConnectInterface connectInterface) { }

}

