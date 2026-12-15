namespace UI;

public class SubmitInputFieldActionUpdater : IUpdater
{
	private readonly Action _onSubmit; //Field offset: 0x10
	private readonly InputFieldView _inputField; //Field offset: 0x18

	public SubmitInputFieldActionUpdater(Action onSubmit, InputFieldView inputField) { }

	public override void Update() { }

}

