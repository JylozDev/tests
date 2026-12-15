namespace Game.Global.ModalDialog.Button;

public class ButtonAgainstInputFieldValidationUpdater : IUpdater
{
	private readonly ModalInputFieldModel _inputField; //Field offset: 0x10
	private readonly ButtonModel _button; //Field offset: 0x18

	public ButtonAgainstInputFieldValidationUpdater(ModalInputFieldModel inputField, ButtonModel button) { }

	public override void Update() { }

}

