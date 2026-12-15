namespace UnityEngine.UIElements.DropMenu;

public class DropMenuItemController : IController
{
	private readonly string _value; //Field offset: 0x10
	private readonly DropMenuModel _model; //Field offset: 0x18
	private readonly VisualElement _container; //Field offset: 0x20
	private readonly DropItemView _view; //Field offset: 0x28

	public DropMenuItemController(string value, DropMenuModel model, VisualElement container) { }

	public override void Activate() { }

	public override void Deactivate() { }

	private void OnFilterChanged(string oldvalue, string newvalue) { }

	private void OnSelectedChanged(string oldvalue, string newvalue) { }

	private void OnViewClicked(MouseDownEvent evt) { }

}

