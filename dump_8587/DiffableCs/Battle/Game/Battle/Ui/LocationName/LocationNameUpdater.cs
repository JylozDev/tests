namespace Game.Battle.Ui.LocationName;

public class LocationNameUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly SettlementModel _settlementModel; //Field offset: 0x18
	private readonly LoadingModel _loadingModel; //Field offset: 0x20
	private readonly RegionUserBattleRoomModel _roomModel; //Field offset: 0x28
	private readonly LocationNameView _view; //Field offset: 0x30
	private readonly LocationNameViewDescriptions _locationNameViewDescriptions; //Field offset: 0x38
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x40
	private readonly IPrimitiveModel<SectorDescription> _conquestSectorModel; //Field offset: 0x48
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x50
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x58
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x60
	private readonly Text<String> _settlementName; //Field offset: 0x68
	private readonly string _hiddenInfoLabel; //Field offset: 0x70
	private bool _showed; //Field offset: 0x78

	public LocationNameUpdater(BattleModel battleModel, GlobalModel globalModel, LocationNameView view, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

