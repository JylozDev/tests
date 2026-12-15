namespace Game.Network;

public class NetworkStateUpdater : IUpdater
{
	private readonly RoomConnectionInfo _userConnectionInfo; //Field offset: 0x10
	private readonly RoomConnectionInfo _regionUserConnectionInfo; //Field offset: 0x18
	private readonly InitedModel _userInitedModel; //Field offset: 0x20
	private readonly InitedModel _regionUserInitedModel; //Field offset: 0x28
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x30
	private readonly INow _userNow; //Field offset: 0x38
	private readonly IRoomConnections _roomConnections; //Field offset: 0x40
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x48
	private readonly GameModel _gameModel; //Field offset: 0x50
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x58
	private readonly RegionUserRealmModel _realmModel; //Field offset: 0x60
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x68
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x70
	private readonly PartyModel _partyModel; //Field offset: 0x78
	private readonly RegionUserClanModel _clanModel; //Field offset: 0x80
	private readonly RegionUserBuySettlementModel _buySettlementModel; //Field offset: 0x88
	private readonly INow _regionUserNow; //Field offset: 0x90
	private readonly RegionUserSettlementModel _regionUserSettlementModel; //Field offset: 0x98
	private readonly LoadingModel _loadingModel; //Field offset: 0xA0
	private readonly IPrimitiveModel<Boolean> _userIsRequesting; //Field offset: 0xA8
	private readonly LoadScreensModel _loadScreensModel; //Field offset: 0xB0

	public NetworkStateUpdater(GameModel model, IRoomConnections roomConnections) { }

	private void ChangeCurrentStep(NetworkStep step) { }

	private void ConnectToRegion() { }

	private void GotoFirstStartGame() { }

	private void GotoMainMenu() { }

	private void InPrisonNotInBattle() { }

	private void InRealmNotInBattle() { }

	private bool IsLeavingCurrentBattle() { }

	private void NeedLoadBattleScreen() { }

	private void NeedLoadScreen(ILoadScreen screen) { }

	private void NotInRegion() { }

	private void ResolveStartGame(bool inBattle) { }

	public override void Update() { }

}

