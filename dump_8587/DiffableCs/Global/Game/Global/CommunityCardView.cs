namespace Game.Global;

public class CommunityCardView : MonoBehaviour
{
	internal enum CommunityAccessState : int
	{
		Available = 0,
		Unavailable = 1,
		Upcoming = 2,
	}

	private enum RequirementsState : int
	{
		HasRequirements = 0,
		NoRequirements = 1,
	}

	[SerializeField]
	private TextLabel<LocalizedString> _name; //Field offset: 0x20
	[SerializeField]
	private TextLabel<LocalizedString> _description; //Field offset: 0x28
	[SerializeField]
	private Image _art; //Field offset: 0x30
	[EnumInfo(typeof(RequirementsState))]
	[SerializeField]
	private EnumStateElement<RequirementsState> _requirementsState; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <RequirementsContainer>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <SelectButton>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <SelectInactiveButton>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[EnumInfo(typeof(CommunityAccessState))]
	[SerializeField]
	private EnumStateElement<CommunityAccessState> <AccessState>k__BackingField; //Field offset: 0x58

	public private EnumStateElement<CommunityAccessState> AccessState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform RequirementsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView SelectButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView SelectInactiveButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CommunityCardView() { }

	[CompilerGenerated]
	public EnumStateElement<CommunityAccessState> get_AccessState() { }

	[CompilerGenerated]
	public RectTransform get_RequirementsContainer() { }

	[CompilerGenerated]
	public CompositeButtonView get_SelectButton() { }

	[CompilerGenerated]
	public ClickButtonView get_SelectInactiveButton() { }

	public void Set(RealmTypeViewDescription description, bool hasRequirements) { }

	[CompilerGenerated]
	private void set_AccessState(EnumStateElement<CommunityAccessState> value) { }

	[CompilerGenerated]
	private void set_RequirementsContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_SelectButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_SelectInactiveButton(ClickButtonView value) { }

}

