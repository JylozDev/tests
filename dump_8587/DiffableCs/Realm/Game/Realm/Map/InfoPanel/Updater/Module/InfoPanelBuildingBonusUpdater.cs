namespace Game.Realm.Map.InfoPanel.Updater.Module;

public class InfoPanelBuildingBonusUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmInfoBonusView[] _views; //Field offset: 0x18
	private readonly SettlementBuildingViewDescriptions _buildingViewDescriptions; //Field offset: 0x20
	private readonly TierViewDescriptions _tierViewDescriptions; //Field offset: 0x28
	private readonly RealmLocalizationKeys _localizationKeys; //Field offset: 0x30
	private readonly RealmVersion _realmVersion; //Field offset: 0x38
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x40
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x48

	public InfoPanelBuildingBonusUpdater(GlobalModel globalModel, RealmModel realmModel, RealmInfoBonusView[] views, SettlementBuildingViewDescriptions buildingViewDescriptions, TierViewDescriptions tierViewDescriptions, RealmLocalizationKeys localizationKeys) { }

	public override void Update() { }

}

