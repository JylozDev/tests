namespace Game.Realm.Map.InfoPanel.Updater.Module;

public class InfoPanelDescriptionUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmInfoDescriptionView _view; //Field offset: 0x18
	private readonly RealmInfoDescriptionView _attentionView; //Field offset: 0x20
	private readonly LocationNameViewDescriptions _locationNameViewDescriptions; //Field offset: 0x28
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x30
	private readonly SettlementBuildingViewDescriptions _buildingViewDescriptions; //Field offset: 0x38
	private readonly TierViewDescriptions _tierViewDescriptions; //Field offset: 0x40
	private readonly RealmVersion _realmVersion; //Field offset: 0x48
	private readonly RegionUserSettlementModel _regionUserSettlementModel; //Field offset: 0x50
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x58
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x60
	private readonly PartyModel _partyModel; //Field offset: 0x68

	public InfoPanelDescriptionUpdater(GlobalModel globalModel, RealmModel realmModel, RealmInfoDescriptionView view, RealmInfoDescriptionView attentionView, GlobalScreenContent globalScreenContent, SettlementBuildingViewDescriptions buildingViewDescriptions) { }

	public override void Update() { }

}

