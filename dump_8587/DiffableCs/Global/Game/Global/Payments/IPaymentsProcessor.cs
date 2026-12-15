namespace Game.Global.Payments;

public interface IPaymentsProcessor
{

	public bool IsOverlayEnabled
	{
		 get { } //Length: 0
	}

	public IAwaiter<IEither`2<PaymentError, PurchaseModel>> AuthorizeOrder(PurchaseModel purchase) { }

	public bool CancelOrder(string orderId) { }

	public bool ConfirmDelivery(string orderId) { }

	public IAwaiter<IEither`2<PaymentError, PurchaseModel>> CreateOrder(TransactionTierDescription tier) { }

	public IAwaiter<IEither`2<PaymentError, Unit>> FinalizeOrder(string orderId) { }

	public bool get_IsOverlayEnabled() { }

	public IAwaiter<IEither`2<PaymentError, Unit>> StoreInfo() { }

}

