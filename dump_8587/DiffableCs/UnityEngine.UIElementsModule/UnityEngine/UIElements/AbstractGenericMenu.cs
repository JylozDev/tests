namespace UnityEngine.UIElements;

public abstract class AbstractGenericMenu
{

	protected AbstractGenericMenu() { }

	public abstract void AddItem(string itemName, bool isChecked, Action action) { }

	public abstract void AddItem(string itemName, bool isChecked, Action<Object> action, object data) { }

	public abstract void AddSeparator(string path) { }

	public abstract void DropDown(Rect position, VisualElement targetElement, DropdownMenuSizeMode dropdownMenuSizeMode = 0) { }

}

