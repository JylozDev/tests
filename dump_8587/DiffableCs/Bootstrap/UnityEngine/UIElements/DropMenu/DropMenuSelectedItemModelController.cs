namespace UnityEngine.UIElements.DropMenu;

public class DropMenuSelectedItemModelController : IController
{
	private readonly DropMenuModel _model; //Field offset: 0x10
	private readonly VisualElement _targetView; //Field offset: 0x18
	private readonly VisualElement _textInput; //Field offset: 0x20
	private readonly DropMenuView _dropMenuView; //Field offset: 0x28

	public DropMenuSelectedItemModelController(DropMenuModel model, VisualElement targetView, VisualElement textInput, DropMenuView dropMenuView) { }

	public override void Activate() { }

	public override void Deactivate() { }

	private void OnFilterChanged(string oldvalue, string newvalue) { }

	private void OnKeyDown(KeyDownEvent evt) { }

}

