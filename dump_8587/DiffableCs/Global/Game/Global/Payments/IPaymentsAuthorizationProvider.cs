namespace Game.Global.Payments;

public interface IPaymentsAuthorizationProvider
{

	public bool TryDequeueAuthorization(out string orderId, out bool authorized) { }

}

