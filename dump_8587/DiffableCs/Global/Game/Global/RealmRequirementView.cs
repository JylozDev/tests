namespace Game.Global;

public class RealmRequirementView : MonoBehaviour
{
	internal enum HelpButtonState : int
	{
		Shown = 0,
		Hidden = 1,
	}

	internal enum RequirementState : int
	{
		Completed = 0,
		NotCompleted = 1,
	}

	[SerializeField]
	private TextLabel<LocalizedString> _text; //Field offset: 0x20
	[CompilerGenerated]
	[EnumInfo(typeof(RequirementState))]
	[SerializeField]
	private EnumStateElement<RequirementState> <State>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[EnumInfo(typeof(HelpButtonState))]
	[SerializeField]
	private EnumStateElement<HelpButtonState> <HelpButtonVisibility>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <HelpButton>k__BackingField; //Field offset: 0x38

	public private CompositeButtonView HelpButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<HelpButtonState> HelpButtonVisibility
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RequirementState> State
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmRequirementView() { }

	[CompilerGenerated]
	public CompositeButtonView get_HelpButton() { }

	[CompilerGenerated]
	public EnumStateElement<HelpButtonState> get_HelpButtonVisibility() { }

	[CompilerGenerated]
	public EnumStateElement<RequirementState> get_State() { }

	public void Set(IText text) { }

	[CompilerGenerated]
	private void set_HelpButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_HelpButtonVisibility(EnumStateElement<HelpButtonState> value) { }

	[CompilerGenerated]
	private void set_State(EnumStateElement<RequirementState> value) { }

}

