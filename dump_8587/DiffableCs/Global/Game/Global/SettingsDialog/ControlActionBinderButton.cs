namespace Game.Global.SettingsDialog;

public class ControlActionBinderButton : MonoBehaviour
{
	internal enum BinderEmptyState : int
	{
		NotEmpty = 0,
		Empty = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private ControlActionBinderView <Parent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <Button>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TMP_Text <Text>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <LoadingState>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<BinderEmptyState> <EmptyState>k__BackingField; //Field offset: 0x40

	public private ClickButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<BinderEmptyState> EmptyState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StateGroup LoadingState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ControlActionBinderView Parent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TMP_Text Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ControlActionBinderButton() { }

	[CompilerGenerated]
	public ClickButtonView get_Button() { }

	[CompilerGenerated]
	public EnumStateElement<BinderEmptyState> get_EmptyState() { }

	[CompilerGenerated]
	public StateGroup get_LoadingState() { }

	[CompilerGenerated]
	public ControlActionBinderView get_Parent() { }

	[CompilerGenerated]
	public TMP_Text get_Text() { }

	[CompilerGenerated]
	private void set_Button(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_EmptyState(EnumStateElement<BinderEmptyState> value) { }

	[CompilerGenerated]
	private void set_LoadingState(StateGroup value) { }

	[CompilerGenerated]
	private void set_Parent(ControlActionBinderView value) { }

	[CompilerGenerated]
	private void set_Text(TMP_Text value) { }

	public void SetInteractable(bool isInteractable) { }

}

