namespace Game.Network;

public class NetworkAnalyticsUpdater : IUpdater
{
	private readonly RoomConnectionInfo _userConnectionInfo; //Field offset: 0x10
	private readonly RoomConnectionInfo _regionUserConnectionInfo; //Field offset: 0x18
	private readonly RoomConnectionInfo _battleConnectionInfo; //Field offset: 0x20
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x28
	private readonly AnalyticsGlobalModel _analyticsGlobalModel; //Field offset: 0x30
	private bool _isUserAuthorized; //Field offset: 0x38
	private bool _isRegionUserAuthorized; //Field offset: 0x39
	private bool _isBattleAuthorized; //Field offset: 0x3A

	public NetworkAnalyticsUpdater(RoomConnectionInfo userConnectionInfo, RoomConnectionInfo regionUserConnectionInfo, RoomConnectionInfo battleConnectionInfo, RegionUserBattleRoomModel battleRoomModel, AnalyticsGlobalModel analyticsGlobalModel) { }

	public override void Update() { }

}

