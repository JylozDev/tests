namespace Game.Global;

public class RealmEntryView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String, Int32> <RealmIdLabel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <RealmNameLabel>k__BackingField; //Field offset: 0x28
	[EnumInfo(typeof(LineOccupancy))]
	[SerializeField]
	public EnumStateElement<LineOccupancy> _lineOccupancyState; //Field offset: 0x30
	[EnumInfo(typeof(RealmOccupancy))]
	[SerializeField]
	private EnumStateElement<RealmOccupancy> _realmOccupancyState; //Field offset: 0x38
	[CompilerGenerated]
	[EnumInfo(typeof(RealmEntrySelection))]
	[SerializeField]
	private EnumStateElement<RealmEntrySelection> <RealmSelectionState>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[EnumInfo(typeof(RealmRecommendation))]
	[SerializeField]
	private EnumStateElement<RealmRecommendation> <RealmRecommendationState>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Boolean, Boolean, TimeSpan> <RealmAgeLabel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <RealmSizeLabel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <OldRealmTooltipContainer>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <TooltipButton>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private SwitchRealmFriendsView <Friends>k__BackingField; //Field offset: 0x78

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SwitchRealmFriendsView Friends
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform OldRealmTooltipContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Boolean, Boolean, TimeSpan> RealmAgeLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<String, Int32> RealmIdLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextMeshProUGUI RealmNameLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RealmRecommendation> RealmRecommendationState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RealmEntrySelection> RealmSelectionState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> RealmSizeLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView TooltipButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmEntryView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	public SwitchRealmFriendsView get_Friends() { }

	[CompilerGenerated]
	public RectTransform get_OldRealmTooltipContainer() { }

	[CompilerGenerated]
	public TextLabel<Boolean, Boolean, TimeSpan> get_RealmAgeLabel() { }

	[CompilerGenerated]
	public TextLabel<String, Int32> get_RealmIdLabel() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_RealmNameLabel() { }

	[CompilerGenerated]
	public EnumStateElement<RealmRecommendation> get_RealmRecommendationState() { }

	[CompilerGenerated]
	public EnumStateElement<RealmEntrySelection> get_RealmSelectionState() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_RealmSizeLabel() { }

	[CompilerGenerated]
	public CompositeButtonView get_TooltipButton() { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Friends(SwitchRealmFriendsView value) { }

	[CompilerGenerated]
	private void set_OldRealmTooltipContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_RealmAgeLabel(TextLabel<Boolean, Boolean, TimeSpan> value) { }

	[CompilerGenerated]
	private void set_RealmIdLabel(TextLabel<String, Int32> value) { }

	[CompilerGenerated]
	private void set_RealmNameLabel(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_RealmRecommendationState(EnumStateElement<RealmRecommendation> value) { }

	[CompilerGenerated]
	private void set_RealmSelectionState(EnumStateElement<RealmEntrySelection> value) { }

	[CompilerGenerated]
	private void set_RealmSizeLabel(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_TooltipButton(CompositeButtonView value) { }

	public void SetOccupancyState(RealmOccupancy occupancy) { }

}

