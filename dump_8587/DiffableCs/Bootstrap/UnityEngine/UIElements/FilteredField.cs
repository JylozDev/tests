namespace UnityEngine.UIElements;

public abstract class FilteredField : TextField
{
	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string dropdownUssClassName; //Field offset: 0x8
	public static readonly string inputTextUssClassName; //Field offset: 0x10
	public static readonly string invalidTextUssClassName; //Field offset: 0x18
	protected readonly TextElement _textElement; //Field offset: 0x368
	public readonly DropMenuView DropMenu; //Field offset: 0x370
	private readonly VisualElement _dropdownButton; //Field offset: 0x378

	private static FilteredField() { }

	protected FilteredField() { }

	protected FilteredField(string label) { }

	private void OnAttach(AttachToPanelEvent evt) { }

	private void OnDetach(DetachFromPanelEvent evt) { }

	private void OnDropdown(ClickEvent evt) { }

	private void OnMenuItemsChanged(string obj) { }

	private void OnValueChanged(ChangeEvent<String> evt) { }

	protected void UpdateTextElement() { }

}

