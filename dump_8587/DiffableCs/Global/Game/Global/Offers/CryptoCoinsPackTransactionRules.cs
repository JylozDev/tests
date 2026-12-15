namespace Game.Global.Offers;

public static class CryptoCoinsPackTransactionRules
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public CryptoCoinsPackDescription pack; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal bool <GetTransaction>b__0(TransactionDescription t) { }

	}

	[CompilerGenerated]
	private struct <PurchaseTransaction>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<IValue, IValue>> <>t__builder; //Field offset: 0x8
		public IPaymentsProcessor paymentsProcessor; //Field offset: 0x10
		public TransactionDescription transaction; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public static string GetPriceText(TransactionDescription transaction, SteamCurrencyDescription currency) { }

	public static TransactionDescription GetTransaction(CryptoCoinsPackDescription pack) { }

	[AsyncStateMachine(typeof(<PurchaseTransaction>d__2))]
	public static IAwaiter<IEither`2<IValue, IValue>> PurchaseTransaction(TransactionDescription transaction, IPaymentsProcessor paymentsProcessor) { }

}

