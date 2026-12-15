namespace Game.Realm.Map.InfoPanel;

public class InfoPanelTwoButtonsEnterUpdater : IUpdater
{
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly RealmInfoPanelDialogView _view; //Field offset: 0x20
	private readonly RealmModel _realmModel; //Field offset: 0x28
	private readonly RealmLocalizationKeys _localizationKeys; //Field offset: 0x30
	private readonly PartyModel _partyModel; //Field offset: 0x38
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x40

	public InfoPanelTwoButtonsEnterUpdater(NetworkStatusModel networkStatusModel, GlobalModel globalModel, RealmInfoPanelDialogView view, RealmModel realmModel, RealmLocalizationKeys localizationKeys) { }

	private bool HasAnyMemberInRealm() { }

	private void SetEnterButtonState(ClickableButtonWithLoadingView buttonView, bool isLoading) { }

	public override void Update() { }

}

