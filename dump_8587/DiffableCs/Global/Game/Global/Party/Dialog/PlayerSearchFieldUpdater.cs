namespace Game.Global.Party.Dialog;

public class PlayerSearchFieldUpdater : IUpdater
{
	private readonly int _minPublicIdLength; //Field offset: 0x10
	private readonly int _maxPublicIdLength; //Field offset: 0x14
	private readonly PartyManagerDialogView _dialogView; //Field offset: 0x18
	private readonly PartyModel _partyModel; //Field offset: 0x20
	private readonly PartyManagerDialogModel _partyManagerDialogModel; //Field offset: 0x28
	private readonly FieldValidationLocalization _fieldValidationLocalization; //Field offset: 0x30
	private readonly PartyLocalization _partyLocalization; //Field offset: 0x38
	private readonly Text<Int32> _nameLengthValidation; //Field offset: 0x40
	private bool _wasFocusedOnce; //Field offset: 0x48

	public PlayerSearchFieldUpdater(PartyManagerDialogView dialogView, PartyModel partyModel, PartyManagerDialogModel partyManagerDialogModel, GlobalScreenContent globalScreenContent) { }

	private InputFieldState GetState(bool isValid, IText nameValidText, out IText tip) { }

	private bool IsNameValid(string name, out IText errorMessage) { }

	public override void Update() { }

}

