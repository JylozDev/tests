namespace UnityEngine.UIElements.DropMenu;

public class DropMenuTextFieldFilterModelController : IController
{
	private readonly BaseField<String> _view; //Field offset: 0x10
	private readonly Property<String> _model; //Field offset: 0x18

	public DropMenuTextFieldFilterModelController(Property<String> model, TextInputBaseField<String> view) { }

	public override void Activate() { }

	public override void Deactivate() { }

	private void OnFieldChanged(ChangeEvent<String> evt) { }

	private void OnValueChanged(string oldValue, string newValue) { }

}

