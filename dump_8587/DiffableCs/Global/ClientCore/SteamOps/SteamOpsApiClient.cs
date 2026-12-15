namespace ClientCore.SteamOps;

public class SteamOpsApiClient : ISteamOpsApiClient
{
	[CompilerGenerated]
	private struct <AuthorizeOrder>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<PaymentError, OrderResponse>> <>t__builder; //Field offset: 0x8
		public string steamTicket; //Field offset: 0x10
		public SteamOpsApiClient <>4__this; //Field offset: 0x18
		public long orderId; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateOrder>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<PaymentError, OrderResponse>> <>t__builder; //Field offset: 0x8
		public string steamTicket; //Field offset: 0x10
		public CreateOrderRequest request; //Field offset: 0x18
		public SteamOpsApiClient <>4__this; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Send>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<String, HttpResponse>> <>t__builder; //Field offset: 0x8
		public SteamOpsApiClient <>4__this; //Field offset: 0x10
		public string path; //Field offset: 0x18
		public int attemptsCount; //Field offset: 0x20
		public Byte[] content; //Field offset: 0x28
		public HttpMethod method; //Field offset: 0x30
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Key", "Value"})]
		public ValueTuple<String, String>[] headers; //Field offset: 0x38
		private int <attempt>5__2; //Field offset: 0x40
		private Uri <uri>5__3; //Field offset: 0x48
		private object <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StoreInfo>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<PaymentError, StoreInfoResponse>> <>t__builder; //Field offset: 0x8
		public string steamTicket; //Field offset: 0x10
		public SteamOpsApiClient <>4__this; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _singleAttempt = 1; //Field offset: 0x0
	private readonly IHttpTransport _transport; //Field offset: 0x10
	private readonly IUrlSelector _urlSelector; //Field offset: 0x18
	private readonly int _storeInfoAttemptsCount; //Field offset: 0x20

	public SteamOpsApiClient(IHttpTransport transport, IUrlSelector urlSelector, int storeInfoAttemptsCount) { }

	[AsyncStateMachine(typeof(<AuthorizeOrder>d__7))]
	public override IAwaiter<IEither`2<PaymentError, OrderResponse>> AuthorizeOrder(string steamTicket, long orderId) { }

	[AsyncStateMachine(typeof(<CreateOrder>d__6))]
	public override IAwaiter<IEither`2<PaymentError, OrderResponse>> CreateOrder(string steamTicket, CreateOrderRequest request) { }

	private static string FailReason(IEither<String, HttpResponse> response) { }

	private static bool IsRetryable(IEither<String, HttpResponse> response) { }

	private IEither<PaymentError, T> Parse(IEither<String, HttpResponse> response) { }

	[AsyncStateMachine(typeof(<Send>d__8))]
	private IAwaiter<IEither`2<String, HttpResponse>> Send(HttpMethod method, string path, ValueTuple<String, String>[] headers, Byte[] content, int attemptsCount) { }

	[AsyncStateMachine(typeof(<StoreInfo>d__5))]
	public override IAwaiter<IEither`2<PaymentError, StoreInfoResponse>> StoreInfo(string steamTicket) { }

}

