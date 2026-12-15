namespace Game.Realm.Map.InfoPanel;

public class InfoPanelSoloTabsUpdater : IUpdater
{
	private readonly RealmInfoPanelDialogView _view; //Field offset: 0x10
	private readonly RealmModel _realmModel; //Field offset: 0x18
	private readonly PartyModel _partyModel; //Field offset: 0x20
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x28
	private SoloModeTab _savedSoloTab; //Field offset: 0x30

	public InfoPanelSoloTabsUpdater(RealmInfoPanelDialogView view, RealmModel realmModel, PartyModel partyModel, PlayerPrefsModel playerPrefsModel) { }

	public override void Update() { }

}

