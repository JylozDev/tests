namespace Game.Network;

public class NetworkUpdater : IUpdater
{
	private const string _proxyPreferredCountry = "RU"; //Field offset: 0x0
	private readonly IUpdater[] _updaters; //Field offset: 0x10

	public NetworkUpdater(GameModel gameModel, UserClientData userData, RegionUserClientData regionUserData, RealmInfoData realmInfoData, RealmInfoSourceModel realmInfoSourceModel, NetworkConfig networkConfig, IRoomConnections roomConnections, ClientHost userHost, ClientHost regionUserHost, ClientHost battleHost, IGhApiClient ghApiClient, IUrlSelector ghUrlSelector, INow now, ConnectGameLoggerModel connectGameLoggerModel, IDns dns, IPing ping, ISelector<IPAddress> addressSelector, GameErrorHandler gameErrorHandler, GameConfig gameConfig, AnalyticsGlobalModel analyticsGlobalModel, IScheduler scheduler, ProxyAddressesModel proxyAddressesModel, BuiltInLocalization builtInLocalization) { }

	public override void Update() { }

}

