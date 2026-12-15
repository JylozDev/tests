namespace Network;

public class UserConnectUpdater : ConnectUpdater
{
	private readonly NetworkConfig _networkConfig; //Field offset: 0xA0
	private readonly ConnectionState _connectionState; //Field offset: 0xA8

	protected virtual bool NeedConnectSpecial
	{
		 get { } //Length: 3
	}

	public UserConnectUpdater(ClientHost host, IPeerConnection peerConnection, ConnectionState connectionState, NetworkConfig networkConfig, RoomConnectionInfo connectionInfo, IDns dns, IPing unityPing, ConnectGameLoggerModel connectGameLoggerModel, IScheduler scheduler, ProxyAddressesModel proxyAddressesModel, bool isProxyPreferredByCountry, ISelector<IPAddress> addressSelector, IFluentAnalyticsBatchProvider analyticsBatchProvider, string analyticsSessionId) { }

	protected virtual void AuthorizeFailed() { }

	protected virtual void AuthorizeSucceeded() { }

	protected virtual bool get_NeedConnectSpecial() { }

}

