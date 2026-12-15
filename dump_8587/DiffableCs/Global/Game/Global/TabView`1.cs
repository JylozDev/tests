namespace Game.Global;

[Obsolete("Переходим на ChosenClickUpdater и ChosenTabView")]
public class TabView
{
	[CompilerGenerated]
	[SerializeField]
	private T <Tab>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <State>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private bool <ScrollEnabled>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private GameObject _notification; //Field offset: 0x0
	private Nullable<Boolean> _isActive; //Field offset: 0x0
	private Nullable<TransitionType> _state; //Field offset: 0x0

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool ScrollEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private StateGroup State
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private T Tab
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TabView`1() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	public bool get_ScrollEnabled() { }

	[CompilerGenerated]
	public StateGroup get_State() { }

	[CompilerGenerated]
	public T get_Tab() { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ScrollEnabled(bool value) { }

	[CompilerGenerated]
	private void set_State(StateGroup value) { }

	[CompilerGenerated]
	private void set_Tab(T value) { }

	public void SetActive(bool value) { }

	public void SetNotification(bool active) { }

	public void SetSelected(bool isSelected) { }

}

