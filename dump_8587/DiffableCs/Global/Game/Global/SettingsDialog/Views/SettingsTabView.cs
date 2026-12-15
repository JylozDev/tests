namespace Game.Global.SettingsDialog.Views;

public abstract class SettingsTabView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private SettingsElementView[] <ElementsView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private Canvas _canvas; //Field offset: 0x28
	[SerializeField]
	private GraphicRaycaster _graphicRaycaster; //Field offset: 0x30
	[SerializeField]
	private LayoutElement _layoutElement; //Field offset: 0x38

	public private SettingsElementView[] ElementsView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected SettingsTabView() { }

	[CompilerGenerated]
	public SettingsElementView[] get_ElementsView() { }

	[CompilerGenerated]
	private void set_ElementsView(SettingsElementView[] value) { }

	public void SetVisible(bool isVisible) { }

}

