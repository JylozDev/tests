namespace Game.Realm.Map.InfoPanel.Updater.Module;

public class InfoPanelPopulationUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmInfoPopulationView _view; //Field offset: 0x18
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x20
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x28
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x30
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x38
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x40

	public InfoPanelPopulationUpdater(GlobalModel globalModel, RealmModel realmModel, RealmInfoPopulationView view) { }

	public override void Update() { }

}

