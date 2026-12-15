namespace Game.Network;

public class NetworkCommandUpdater : IUpdater
{
	private readonly IRoomConnections _roomConnections; //Field offset: 0x10
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly ConnectionState _connectionState; //Field offset: 0x28
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x30
	private readonly RegionUserBattleRoomModel _regionUserBattleRoomModel; //Field offset: 0x38
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x40
	private readonly RegionUserRealmModel _regionUserRealmModel; //Field offset: 0x48

	public NetworkCommandUpdater(GameModel model, IRoomConnections roomConnections) { }

	private void LeaveParty() { }

	private void SwitchRegion(RegionClusterDescription region, bool inBattle) { }

	public override void Update() { }

}

