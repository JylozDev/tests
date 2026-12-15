namespace Game.Realm.Map.InfoPanel.Module;

public class InfoPanelTitleUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x18
	private readonly RealmInfoTitleView _view; //Field offset: 0x20
	private readonly LocationNameViewDescriptions _locationNameViewDescriptions; //Field offset: 0x28
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x30
	private readonly SettlementBuildingViewDescriptions _buildingViewDescriptions; //Field offset: 0x38
	private readonly Text<LocalizedString> _sectorCenterHeader; //Field offset: 0x40
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x48
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x50
	private readonly Text _hiddenInfoLabel; //Field offset: 0x58
	private readonly string _hiddenInfo; //Field offset: 0x60

	public InfoPanelTitleUpdater(GlobalModel globalModel, RealmModel realmModel, RealmInfoTitleView view, GlobalScreenContent globalScreenContent, RealmScreenContent realmScreenContent) { }

	public override void Update() { }

}

