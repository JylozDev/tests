namespace Game.Global.Payments;

public class EmptyPaymentsProcessor : IPaymentsProcessor
{
	private static readonly PaymentError _error; //Field offset: 0x0
	private readonly PaymentsModel _paymentsModel; //Field offset: 0x10

	public override bool IsOverlayEnabled
	{
		 get { } //Length: 3
	}

	private static EmptyPaymentsProcessor() { }

	public EmptyPaymentsProcessor(PaymentsModel paymentsModel) { }

	public override IAwaiter<IEither`2<PaymentError, PurchaseModel>> AuthorizeOrder(PurchaseModel purchase) { }

	public override bool CancelOrder(string orderId) { }

	public override bool ConfirmDelivery(string orderId) { }

	public override IAwaiter<IEither`2<PaymentError, PurchaseModel>> CreateOrder(TransactionTierDescription tier) { }

	private static IAwaiter<IEither`2<PaymentError, T>> Failed() { }

	public override IAwaiter<IEither`2<PaymentError, Unit>> FinalizeOrder(string orderId) { }

	public override bool get_IsOverlayEnabled() { }

	public override IAwaiter<IEither`2<PaymentError, Unit>> StoreInfo() { }

}

