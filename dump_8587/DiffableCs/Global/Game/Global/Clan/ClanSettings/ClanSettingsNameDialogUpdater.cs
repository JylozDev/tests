namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsNameDialogUpdater : IUpdater
{
	private readonly ClanSettingsDialogModel _dialogModel; //Field offset: 0x10
	private readonly InputFieldWithErrorView _inputFieldWithErrorView; //Field offset: 0x18
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x20
	private readonly FieldValidationLocalization _fieldValidationLocalization; //Field offset: 0x28
	private readonly ClanModel _clanModel; //Field offset: 0x30
	private bool _wasFocusedOnce; //Field offset: 0x38

	public ClanSettingsNameDialogUpdater(ClanSettingsDialogModel dialogModel, ClanModel clanModel, InputFieldWithErrorView inputFieldWithErrorView, InputFieldWithLimitCounterView inputFieldWithLimitCounterView, GlobalScreenContent globalScreenContent) { }

	private InputFieldState GetState(bool isNameValid, IText nameValidText, out IText tip) { }

	private bool IsNameValid(string name, out IText errorMessage) { }

	public override void Update() { }

	private string UpdateName() { }

}

