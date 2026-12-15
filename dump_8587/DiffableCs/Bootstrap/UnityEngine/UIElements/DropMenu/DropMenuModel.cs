namespace UnityEngine.UIElements.DropMenu;

public class DropMenuModel
{
	public ReactiveList<String> MenuItems; //Field offset: 0x10
	public Property<String> Filter; //Field offset: 0x18
	public Property<String> SelectedItem; //Field offset: 0x20
	public ReactiveList<String> FilteredMenuItems; //Field offset: 0x28
	public Property<Boolean> IsFocused; //Field offset: 0x30
	public Trigger CloseDropMenuTrigger; //Field offset: 0x38

	public DropMenuModel() { }

}

