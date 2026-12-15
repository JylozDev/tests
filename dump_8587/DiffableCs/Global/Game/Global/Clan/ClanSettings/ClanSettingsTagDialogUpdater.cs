namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsTagDialogUpdater : IUpdater
{
	private readonly ClanSettingsDialogModel _dialogModel; //Field offset: 0x10
	private readonly InputFieldWithErrorView _inputField; //Field offset: 0x18
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x20
	private readonly FieldValidationLocalization _fieldValidationLocalization; //Field offset: 0x28
	private readonly ClanModel _clanModel; //Field offset: 0x30
	private readonly Text<Int32> _clanTagLengthValidationTip; //Field offset: 0x38
	private bool _wasFocusedOnce; //Field offset: 0x40

	public ClanSettingsTagDialogUpdater(ClanSettingsDialogModel dialogModel, ClanModel clanModel, InputFieldWithErrorView inputField, InputFieldWithLimitCounterView inputFieldWithLimitCounterView, GlobalScreenContent globalScreenContent) { }

	private InputFieldState GetState(bool isTagValid, IText tagValidText, out IText tip) { }

	private bool IsTagValid(string name, out IText errorMessage) { }

	public override void Update() { }

	private string UpdateTag() { }

}

