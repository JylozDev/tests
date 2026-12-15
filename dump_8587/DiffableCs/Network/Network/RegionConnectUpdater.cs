namespace Network;

public class RegionConnectUpdater : ConnectUpdater
{
	private readonly RoomConnectionInfo _userConnectionInfo; //Field offset: 0xA0

	protected virtual bool NeedConnectSpecial
	{
		 get { } //Length: 30
	}

	public RegionConnectUpdater(ClientHost host, IPeerConnection peerConnection, ConnectionState connectionState, NetworkConfig networkConfig, RoomConnectionInfo connectionInfo, IDns dns, IPing unityPing, ConnectGameLoggerModel connectGameLoggerModel, IScheduler scheduler, ProxyAddressesModel proxyAddressesModel, bool isProxyPreferredByCountry, ISelector<IPAddress> addressSelector, IFluentAnalyticsBatchProvider analyticsBatchProvider, string analyticsSessionId) { }

	protected virtual void AuthorizeFailed() { }

	protected virtual void AuthorizeSucceeded() { }

	protected virtual bool get_NeedConnectSpecial() { }

}

