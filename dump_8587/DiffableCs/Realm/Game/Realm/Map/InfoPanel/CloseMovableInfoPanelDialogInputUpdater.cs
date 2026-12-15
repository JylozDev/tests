namespace Game.Realm.Map.InfoPanel;

public class CloseMovableInfoPanelDialogInputUpdater : IUpdater
{
	private readonly InputActions _inputActions; //Field offset: 0x10
	private readonly InBattleSettingsModel _settingsModel; //Field offset: 0x18
	private readonly RealmModel _realmModel; //Field offset: 0x20
	private readonly InfoPanelDialogModel _dialogModel; //Field offset: 0x28

	public CloseMovableInfoPanelDialogInputUpdater(RealmModel realmModel, InputActions inputActions, InBattleSettingsModel settingsModel) { }

	public override void Update() { }

}

