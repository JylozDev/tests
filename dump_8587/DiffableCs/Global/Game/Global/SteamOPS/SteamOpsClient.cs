namespace Game.Global.SteamOPS;

public class SteamOpsClient
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public SteamOpsClient <>4__this; //Field offset: 0x10
		public CreateOrderRequest request; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal IAwaiter<IEither`2<PaymentError, OrderResponse>> <CreateOrder>b__0(string ticket) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public SteamOpsClient <>4__this; //Field offset: 0x10
		public long orderId; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal IAwaiter<IEither`2<PaymentError, OrderResponse>> <AuthorizeOrder>b__0(string ticket) { }

	}

	[CompilerGenerated]
	private struct <Send>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<PaymentError, T>> <>t__builder; //Field offset: 0x0
		public Func<String, IAwaiter`1<IEither`2<PaymentError, T>>> request; //Field offset: 0x0
		private SteamWebApiTicketProvider <ticketProvider>5__2; //Field offset: 0x0
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StoreInfo>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<PaymentError, StoreInfoResponse>> <>t__builder; //Field offset: 0x8
		public SteamOpsClient <>4__this; //Field offset: 0x10
		private object <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string _ticketIdentity = "store"; //Field offset: 0x0
	private readonly ISteamOpsApiClient _apiClient; //Field offset: 0x10
	private StoreInfoResponse _storeInfoData; //Field offset: 0x18

	public SteamOpsClient(ISteamOpsApiClient apiClient) { }

	[CompilerGenerated]
	private IAwaiter<IEither`2<PaymentError, StoreInfoResponse>> <StoreInfo>b__4_0(string ticket) { }

	public IAwaiter<IEither`2<PaymentError, OrderResponse>> AuthorizeOrder(long orderId) { }

	public IAwaiter<IEither`2<PaymentError, OrderResponse>> CreateOrder(string uid, TransactionDescription transaction, SteamLanguageDescription language) { }

	[AsyncStateMachine(typeof(<Send>d__7`1))]
	private IAwaiter<IEither`2<PaymentError, T>> Send(Func<String, IAwaiter`1<IEither`2<PaymentError, T>>> request) { }

	[AsyncStateMachine(typeof(<StoreInfo>d__4))]
	public IAwaiter<IEither`2<PaymentError, StoreInfoResponse>> StoreInfo() { }

	private bool TryBuildOrderRequest(string uid, TransactionDescription transaction, SteamLanguageDescription language, out CreateOrderRequest request, out PaymentError error) { }

}

