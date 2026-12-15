namespace Game.Start.GameTokenProvider;

public class SteamTokenProvider : ITokenProvider
{
	[CompilerGenerated]
	private struct <Provide>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, String>> <>t__builder; //Field offset: 0x8
		public SteamTokenProvider <>4__this; //Field offset: 0x10
		private Byte[] <ticketBuffer>5__2; //Field offset: 0x18
		private uint <ticketSize>5__3; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _ticketBufferSize = 1024; //Field offset: 0x0
	private readonly IGhApiClient _ghApiClient; //Field offset: 0x10
	private readonly IScheduler _scheduler; //Field offset: 0x18
	private readonly TimeSpan _ticketTimeout; //Field offset: 0x20
	private readonly Callback<GetAuthSessionTicketResponse_t> _callback; //Field offset: 0x28
	private HAuthTicket _ticket; //Field offset: 0x30
	private Nullable<EResult> _ticketResult; //Field offset: 0x34

	public SteamTokenProvider(IGhApiClient ghApiClient, IScheduler scheduler, TimeSpan ticketTimeout) { }

	[CompilerGenerated]
	private bool <Provide>b__8_0() { }

	private void CancelTicket() { }

	private void OnGetAuthSessionTicketResponse(GetAuthSessionTicketResponse_t param) { }

	[AsyncStateMachine(typeof(<Provide>d__8))]
	public override IAwaiter<IEither`2<StartGameError, String>> Provide() { }

}

