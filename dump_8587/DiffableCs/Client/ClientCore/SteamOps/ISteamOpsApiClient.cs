namespace ClientCore.SteamOps;

public interface ISteamOpsApiClient
{

	public IAwaiter<IEither`2<PaymentError, OrderResponse>> AuthorizeOrder(string steamTicket, long orderId) { }

	public IAwaiter<IEither`2<PaymentError, OrderResponse>> CreateOrder(string steamTicket, CreateOrderRequest request) { }

	public IAwaiter<IEither`2<PaymentError, StoreInfoResponse>> StoreInfo(string steamTicket) { }

}

