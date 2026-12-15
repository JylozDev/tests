namespace Game.Steam;

public class SteamWebApiTicketProvider : IDisposable
{
	[CompilerGenerated]
	private struct <Provide>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<String, String>> <>t__builder; //Field offset: 0x8
		public SteamWebApiTicketProvider <>4__this; //Field offset: 0x10
		public string identity; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Callback<GetTicketForWebApiResponse_t> _callback; //Field offset: 0x10
	private Awaiter<IEither`2<String, String>> _awaiter; //Field offset: 0x18
	private HAuthTicket _authTicket; //Field offset: 0x20

	public SteamWebApiTicketProvider() { }

	public void Cancel() { }

	public override void Dispose() { }

	private void OnGetTicketForWebApiResponse(GetTicketForWebApiResponse_t response) { }

	[AsyncStateMachine(typeof(<Provide>d__4))]
	public IAwaiter<IEither`2<String, String>> Provide(string identity) { }

}

