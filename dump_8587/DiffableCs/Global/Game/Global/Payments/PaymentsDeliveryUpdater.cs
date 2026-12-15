namespace Game.Global.Payments;

public class PaymentsDeliveryUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <RemoveConfirmedTransaction>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PaymentsDeliveryUpdater <>4__this; //Field offset: 0x28
		public PurchaseModel purchase; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly UsedTransactionsModel _usedTransactionsModel; //Field offset: 0x10
	private readonly PaymentsModel _paymentsModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnection; //Field offset: 0x20
	private readonly HashSet<String> _failedTransactionIds; //Field offset: 0x28
	private bool _isRequesting; //Field offset: 0x30

	public PaymentsDeliveryUpdater(UsedTransactionsModel usedTransactionsModel, PaymentsModel paymentsModel, IRoomConnection roomConnection) { }

	private void ReadDeliveredTransactions() { }

	[AsyncStateMachine(typeof(<RemoveConfirmedTransaction>d__9))]
	private void RemoveConfirmedTransaction(PurchaseModel purchase) { }

	private void RemoveFinishedPurchases() { }

	private bool TryGetConfirmedPurchase(out PurchaseModel purchase) { }

	public override void Update() { }

}

