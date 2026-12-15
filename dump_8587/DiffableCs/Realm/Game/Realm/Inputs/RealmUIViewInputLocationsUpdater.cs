namespace Game.Realm.Inputs;

public class RealmUIViewInputLocationsUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmUiView _uiView; //Field offset: 0x18
	private readonly RealmLocalizationKeys _localizationKeys; //Field offset: 0x20
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x28
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38

	public RealmUIViewInputLocationsUpdater(RealmModel realmModel, RealmUiView uiView, GlobalModel globalModel, RealmLocalizationKeys localizationKeys) { }

	private void OnCityLocation() { }

	private void OnHomeLocation() { }

	private void OnHubLocation() { }

	private void OnTradeLocation() { }

	public override void Update() { }

}

