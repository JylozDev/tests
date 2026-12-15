namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsDescriptionDialogUpdater : IUpdater
{
	private readonly ClanSettingsDialogModel _dialogModel; //Field offset: 0x10
	private readonly InputFieldWithErrorView _inputFieldWithErrorView; //Field offset: 0x18

	public ClanSettingsDescriptionDialogUpdater(ClanSettingsDialogModel dialogModel, InputFieldWithErrorView inputFieldWithErrorView, InputFieldWithLimitCounterView inputFieldWithLimitCounterView) { }

	public override void Update() { }

}

