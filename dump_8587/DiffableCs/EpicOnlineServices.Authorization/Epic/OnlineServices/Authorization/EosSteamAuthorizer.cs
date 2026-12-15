namespace Epic.OnlineServices.Authorization;

public class EosSteamAuthorizer : IEosAuthorizer
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public EosSteamAuthorizer <>4__this; //Field offset: 0x10
		public ConnectInterface connectInterface; //Field offset: 0x18
		public Awaiter<IEither`2<String, IdToken>> awaiter; //Field offset: 0x20

		public <>c__DisplayClass3_0() { }

		internal void <Authorize>b__0(ref LoginCallbackInfo loginData) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Awaiter<IEither`2<String, IdToken>> awaiter; //Field offset: 0x10
		public EosSteamAuthorizer <>4__this; //Field offset: 0x18
		public ConnectInterface connectInterface; //Field offset: 0x20

		public <>c__DisplayClass4_0() { }

		internal void <CreateUser>b__0(ref CreateUserCallbackInfo createUserData) { }

	}

	[CompilerGenerated]
	private struct <Login>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<String, IdToken>> <>t__builder; //Field offset: 0x8
		public EosSteamAuthorizer <>4__this; //Field offset: 0x10
		public ConnectInterface connectInterface; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string _ticketIdentity = "epiconlineservices"; //Field offset: 0x0
	private readonly SteamWebApiTicketProvider _ticketProvider; //Field offset: 0x10

	public EosSteamAuthorizer() { }

	private IAwaiter<IEither`2<String, IdToken>> Authorize(ConnectInterface connectInterface, string ticket) { }

	private void CopyIdToken(ConnectInterface connectInterface, ProductUserId productUserId, Awaiter<IEither`2<String, IdToken>> awaiter) { }

	private void CreateUser(ConnectInterface connectInterface, ContinuanceToken continuanceToken, Awaiter<IEither`2<String, IdToken>> awaiter) { }

	[AsyncStateMachine(typeof(<Login>d__2))]
	public override IAwaiter<IEither`2<String, IdToken>> Login(ConnectInterface connectInterface) { }

}

