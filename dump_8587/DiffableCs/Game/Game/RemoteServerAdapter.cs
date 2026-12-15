namespace Game;

public class RemoteServerAdapter : IServerAdapter, IDisposableUpdater, IUpdater, IDisposable
{
	private static readonly TimeSpan _steamOpsHttpTimeout; //Field offset: 0x0
	private readonly ISetNow _setNow; //Field offset: 0x10
	private readonly INow _realNow; //Field offset: 0x18
	private readonly IUrlSelector _ghUrlSelector; //Field offset: 0x20
	private readonly IGhApiClient _ghApiClient; //Field offset: 0x28
	private readonly ISteamOpsApiClient _steamOpsApiClient; //Field offset: 0x30
	private readonly IHost _userHost; //Field offset: 0x38
	private readonly IHost _regionHost; //Field offset: 0x40
	private readonly IHost _battleHost; //Field offset: 0x48
	private readonly IDns _dns; //Field offset: 0x50

	private static RemoteServerAdapter() { }

	public RemoteServerAdapter(IHttpTransport httpTransport, NetworkConfig networkConfig, ISetNow setNow, INow realNow, GameConfig gameConfig) { }

	public override ServerConnectionContext CreateServerConnection() { }

	public override void Dispose() { }

	public override void Update() { }

}

