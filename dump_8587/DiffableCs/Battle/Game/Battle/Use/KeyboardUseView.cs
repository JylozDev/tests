namespace Game.Battle.Use;

public class KeyboardUseView : UseView
{
	[CompilerGenerated]
	[Header("Keyboard")]
	[SerializeField]
	private StateGameObject <MouseScrollView>k__BackingField; //Field offset: 0xA8
	private int _selectedIndex; //Field offset: 0xB0

	public StateGameObject MouseScrollView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public KeyboardUseView() { }

	[CompilerGenerated]
	public StateGameObject get_MouseScrollView() { }

	protected virtual void OnHintsCountChanged() { }

	[CompilerGenerated]
	public void set_MouseScrollView(StateGameObject value) { }

	public void SetSelectedAction(int index) { }

	private void UpdateSelection() { }

}

