namespace Game.Network;

public class RegionUserConnectionInfoUpdater : IUpdater
{
	private readonly RegionConnectionData _data; //Field offset: 0x10
	private readonly RoomConnectionInfo _connectionInfo; //Field offset: 0x18
	private readonly AuthorizationInfo _authorizationInfo; //Field offset: 0x20

	public RegionUserConnectionInfoUpdater(RegionConnectionData data, RoomConnectionInfo connectionInfo, AuthorizationInfo authorizationInfo) { }

	public override void Update() { }

}

