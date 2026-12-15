namespace UI;

public class ValueChangeInputFieldActionUpdater : IUpdater
{
	private readonly Action _onValueChanged; //Field offset: 0x10
	private readonly InputFieldView _inputField; //Field offset: 0x18

	public ValueChangeInputFieldActionUpdater(Action onValueChanged, InputFieldView inputField) { }

	public override void Update() { }

}

