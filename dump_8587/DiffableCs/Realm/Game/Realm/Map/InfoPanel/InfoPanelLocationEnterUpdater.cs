namespace Game.Realm.Map.InfoPanel;

public class InfoPanelLocationEnterUpdater : IUpdater
{
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly RealmInfoPanelDialogView _view; //Field offset: 0x28
	private readonly RealmModel _realmModel; //Field offset: 0x30
	private readonly RealmLocalizationKeys _localizationKeys; //Field offset: 0x38

	public InfoPanelLocationEnterUpdater(GlobalModel globalModel, RealmModel realmModel, NetworkStatusModel networkStatusModel, RealmInfoPanelDialogView view, RealmLocalizationKeys localizationKeys) { }

	public override void Update() { }

}

