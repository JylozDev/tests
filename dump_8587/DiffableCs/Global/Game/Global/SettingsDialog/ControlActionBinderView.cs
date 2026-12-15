namespace Game.Global.SettingsDialog;

public class ControlActionBinderView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <LocalizeStringEvent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ControlActionBinderButton <PrimaryButtonView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ControlActionBinderButton <SecondaryButtonView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <DeleteButton>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private GameObject <Warning>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private StateGroup _interactableStateGroup; //Field offset: 0x48

	public private CompositeButtonView DeleteButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LocalizeStringEvent LocalizeStringEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private ControlActionBinderButton PrimaryButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ControlActionBinderButton SecondaryButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject Warning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ControlActionBinderView() { }

	[CompilerGenerated]
	public CompositeButtonView get_DeleteButton() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_LocalizeStringEvent() { }

	[CompilerGenerated]
	public ControlActionBinderButton get_PrimaryButtonView() { }

	[CompilerGenerated]
	public ControlActionBinderButton get_SecondaryButtonView() { }

	[CompilerGenerated]
	public GameObject get_Warning() { }

	[CompilerGenerated]
	private void set_DeleteButton(CompositeButtonView value) { }

	[CompilerGenerated]
	public void set_LocalizeStringEvent(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_PrimaryButtonView(ControlActionBinderButton value) { }

	[CompilerGenerated]
	private void set_SecondaryButtonView(ControlActionBinderButton value) { }

	[CompilerGenerated]
	private void set_Warning(GameObject value) { }

	public void SetInteractable(bool isInteractable) { }

}

