namespace UnityEngine.UIElements.DropMenu;

public class DropMenuItemsController : IController
{
	private readonly DropMenuModel _model; //Field offset: 0x10
	private readonly VisualElement _container; //Field offset: 0x18
	private readonly Dictionary<String, IController> _controllers; //Field offset: 0x20

	public DropMenuItemsController(DropMenuModel model, VisualElement container) { }

	public override void Activate() { }

	public override void Deactivate() { }

	private void OnAdded(string value) { }

	private void OnCleared() { }

	private void OnRemoved(string value) { }

}

