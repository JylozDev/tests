namespace Game.Realm.Map.InfoPanel.Module;

public class InfoPanelSettlementNameReportUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x18
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x20
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x28
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x30
	private readonly CompositeButtonView _button; //Field offset: 0x38
	private bool _isVisible; //Field offset: 0x40
	private bool _isInteractable; //Field offset: 0x41

	public InfoPanelSettlementNameReportUpdater(GlobalModel globalModel, RealmModel realmModel, GeneralContextActionRules contextActionRules, CompositeButtonView button) { }

	private void SetInteractable(bool isInteractable) { }

	public override void Update() { }

}

