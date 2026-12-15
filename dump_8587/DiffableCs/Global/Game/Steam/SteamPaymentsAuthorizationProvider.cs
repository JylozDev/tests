namespace Game.Steam;

public class SteamPaymentsAuthorizationProvider : IPaymentsAuthorizationProvider
{
	private readonly ISteamAdapter _steamAdapter; //Field offset: 0x10

	public SteamPaymentsAuthorizationProvider(ISteamAdapter steamAdapter) { }

	public override bool TryDequeueAuthorization(out string orderId, out bool authorized) { }

}

