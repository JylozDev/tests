namespace UnityEngine.UIElements.DropMenu;

public class DropItemView : VisualElement
{
	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x8
	public static readonly string checkerUssClassName; //Field offset: 0x10
	public static readonly string checkedCheckerUssClassName; //Field offset: 0x18
	public static readonly string selectedUssClassName; //Field offset: 0x20
	private readonly VisualElement _checker; //Field offset: 0x2C8

	private static DropItemView() { }

	public DropItemView(string label) { }

	public void SetChecked(bool value) { }

	public void SetSelected(bool value) { }

}

