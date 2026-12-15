namespace Game.Realm.Map.InfoPanel.Updater.Module;

public class InfoPanelDefenderViewUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18
	private readonly RealmInfoProtectView _view; //Field offset: 0x20
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x28
	private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions; //Field offset: 0x30
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x38
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x40
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x48
	private readonly string _hiddenInfo; //Field offset: 0x50
	private SectorDescription _lastSectorDescription; //Field offset: 0x58
	private ClanBattleBetModel _betModel; //Field offset: 0x60

	public InfoPanelDefenderViewUpdater(GlobalModel globalModel, RealmModel realmModel, ClanModel clanModel, RealmInfoProtectView view, GlobalScreenContent globalScreenContent) { }

	private void HideClan() { }

	public override void Update() { }

	private void UpdateClan(ClanConquestSectorModel clanConquestSectorModel) { }

}

