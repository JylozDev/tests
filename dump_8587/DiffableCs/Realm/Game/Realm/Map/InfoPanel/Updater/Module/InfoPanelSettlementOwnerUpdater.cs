namespace Game.Realm.Map.InfoPanel.Updater.Module;

public class InfoPanelSettlementOwnerUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly RealmInfoSettlementOwnerView _ownerView; //Field offset: 0x20
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x28
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x30
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x38
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x40
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x48
	private readonly string _hiddenInfo; //Field offset: 0x50
	private readonly string _unknownOwner; //Field offset: 0x58

	public InfoPanelSettlementOwnerUpdater(GlobalModel globalModel, RealmModel realmModel, RealmInfoSettlementOwnerView ownerView, NetworkStatusModel networkStatusModel, Text hiddenInfoLabel, LocalizedString unknownOwner) { }

	public override void Update() { }

}

