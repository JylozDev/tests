namespace Game.Global.SteamOPS;

public class SteamOpsPaymentsProcessor : IPaymentsProcessor
{
	[CompilerGenerated]
	private struct <Authorize>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<PaymentError, OrderResponse>> <>t__builder; //Field offset: 0x8
		public string orderId; //Field offset: 0x10
		public SteamOpsPaymentsProcessor <>4__this; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthorizeOrder>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<PaymentError, PurchaseModel>> <>t__builder; //Field offset: 0x8
		public PurchaseModel purchase; //Field offset: 0x10
		public SteamOpsPaymentsProcessor <>4__this; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateOrder>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<PaymentError, PurchaseModel>> <>t__builder; //Field offset: 0x8
		public SteamOpsPaymentsProcessor <>4__this; //Field offset: 0x10
		public TransactionTierDescription tier; //Field offset: 0x18
		private TransactionDescription <transaction>5__2; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FinalizeOrder>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<PaymentError, Unit>> <>t__builder; //Field offset: 0x8
		public SteamOpsPaymentsProcessor <>4__this; //Field offset: 0x10
		public string orderId; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadStoreInfo>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<PaymentError, Unit>> <>t__builder; //Field offset: 0x8
		public SteamOpsPaymentsProcessor <>4__this; //Field offset: 0x10
		private object <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly SteamOpsClient _client; //Field offset: 0x10
	private readonly PaymentsModel _paymentsModel; //Field offset: 0x18
	private readonly ConnectionState _connectionState; //Field offset: 0x20
	private readonly ISteamAdapter _steamAdapter; //Field offset: 0x28
	private IAwaiter<IEither`2<PaymentError, Unit>> _storeInfoAwaiter; //Field offset: 0x30

	public override bool IsOverlayEnabled
	{
		 get { } //Length: 73
	}

	public SteamOpsPaymentsProcessor(ISteamOpsApiClient apiClient, PaymentsModel paymentsModel, ConnectionState connectionState, ISteamAdapter steamAdapter) { }

	[AsyncStateMachine(typeof(<Authorize>d__13))]
	private IAwaiter<IEither`2<PaymentError, OrderResponse>> Authorize(string orderId) { }

	[AsyncStateMachine(typeof(<AuthorizeOrder>d__11))]
	public override IAwaiter<IEither`2<PaymentError, PurchaseModel>> AuthorizeOrder(PurchaseModel purchase) { }

	public override bool CancelOrder(string orderId) { }

	public override bool ConfirmDelivery(string orderId) { }

	[AsyncStateMachine(typeof(<CreateOrder>d__10))]
	public override IAwaiter<IEither`2<PaymentError, PurchaseModel>> CreateOrder(TransactionTierDescription tier) { }

	[AsyncStateMachine(typeof(<FinalizeOrder>d__12))]
	public override IAwaiter<IEither`2<PaymentError, Unit>> FinalizeOrder(string orderId) { }

	public override bool get_IsOverlayEnabled() { }

	[AsyncStateMachine(typeof(<LoadStoreInfo>d__9))]
	private IAwaiter<IEither`2<PaymentError, Unit>> LoadStoreInfo() { }

	public override IAwaiter<IEither`2<PaymentError, Unit>> StoreInfo() { }

}

