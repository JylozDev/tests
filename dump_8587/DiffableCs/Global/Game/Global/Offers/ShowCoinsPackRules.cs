namespace Game.Global.Offers;

public static class ShowCoinsPackRules
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		private struct <<BuyCoinsNotEnough>g__OnModalConfirm|0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass7_0 <>4__this; //Field offset: 0x28
			private object <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public bool isInProgress; //Field offset: 0x10
		public IPaymentsProcessor paymentsProcessor; //Field offset: 0x18
		public ModalDialogModel modalDialogModel; //Field offset: 0x20
		public CryptoCoinsPackViewDescriptions viewDescriptions; //Field offset: 0x28
		public BattleActions inputActions; //Field offset: 0x30
		public ProcessingScreenModel processingScreenModel; //Field offset: 0x38
		public LocalizedString processingDescription; //Field offset: 0x40
		public TransactionDescription transaction; //Field offset: 0x48
		public ModalDialogData dialogData; //Field offset: 0x50
		public bool isCompleted; //Field offset: 0x58
		public Awaiter<IEither`2<String, Unit>> awaiter; //Field offset: 0x60
		public PaymentsModel paymentsModel; //Field offset: 0x68

		public <>c__DisplayClass7_0() { }

		internal void <BuyCoinsNotEnough>g__Complete|3(IEither<String, Unit> result) { }

		internal bool <BuyCoinsNotEnough>g__IsBuyButtonActive|4() { }

		internal void <BuyCoinsNotEnough>g__OnModalCancel|1() { }

		internal void <BuyCoinsNotEnough>g__OnModalClosed|2() { }

		[AsyncStateMachine(typeof(<<BuyCoinsNotEnough>g__OnModalConfirm|0>d))]
		internal void <BuyCoinsNotEnough>g__OnModalConfirm|0() { }

	}

	public const string CanceledByUserAwaiter = "canceled_by_user"; //Field offset: 0x0
	public const string HasNoPack = "canceled_by_user"; //Field offset: 0x0
	public const string Unavailable = "unavailable"; //Field offset: 0x0
	private static readonly IEither<String, Unit> _okEither; //Field offset: 0x0
	private static readonly IEither<String, Unit> _canceledByUserEither; //Field offset: 0x8
	private static readonly IEither<String, Unit> _hasNoPackEither; //Field offset: 0x10
	private static readonly IEither<String, Unit> _unavailableEither; //Field offset: 0x18

	private static ShowCoinsPackRules() { }

	public static IAwaiter<IEither`2<String, Unit>> BuyCoinsNotEnough(int needCryptoCoins, ICoinsReadonlyModel cryptoCoinsModel, ICoinsReadonlyModel coinsModel, ModalDialogModel modalDialogModel, IRoomConnection roomConnection, IPaymentsProcessor paymentsProcessor, PaymentsModel paymentsModel, CryptoCoinsPackViewDescriptions viewDescriptions, ProcessingScreenModel processingScreenModel, LocalizedString processingDescription, BattleActions inputActions) { }

	public static void ShowSteamOverlayRequirement(ModalDialogModel modalDialogModel, CryptoCoinsPackViewDescriptions viewDescriptions, BattleActions inputActions) { }

	private static bool TryGetCoinsPack(int needCoins, out CryptoCoinsPackDescription result) { }

}

