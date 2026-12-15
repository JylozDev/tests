namespace UnityEngine.UIElements.DropMenu;

public class DropMenuView : VisualElement
{
	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string scrollViewUssClassName; //Field offset: 0x8
	public static readonly string scrollRightAnchorViewUssClassName; //Field offset: 0x10
	public static readonly string scrollBottomAnchorViewUssClassName; //Field offset: 0x18
	private readonly VisualElement _targetView; //Field offset: 0x2C8
	private readonly IController[] _controllers; //Field offset: 0x2D0
	private readonly DropMenuModel _model; //Field offset: 0x2D8
	private readonly DropMenuFocusController _focusController; //Field offset: 0x2E0
	[CompilerGenerated]
	private readonly ScrollView <ScrollView>k__BackingField; //Field offset: 0x2E8

	public ReactiveList<String> MenuItems
	{
		 get { } //Length: 30
	}

	public ScrollView ScrollView
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static DropMenuView() { }

	public DropMenuView(TextInputBaseField<String> targetView) { }

	private DropMenuView(VisualElement targetView) { }

	private void Activate() { }

	private void Deactivate() { }

	public ReactiveList<String> get_MenuItems() { }

	[CompilerGenerated]
	public ScrollView get_ScrollView() { }

	private void OnAttachTarget(AttachToPanelEvent evt) { }

	private void OnCloseDropMenuTriggerCall() { }

	private void OnDetachTarget(DetachFromPanelEvent evt) { }

	private void OnIsFocusedChanged(bool oldvalue, bool newvalue) { }

}

