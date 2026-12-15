namespace Game.Global.UI.Tooltip;

public class VendorTreeRequirementsView : MonoBehaviour
{
	internal enum Condition : int
	{
		IsMet = 0,
		IsNotMet = 1,
		Empty = 2,
	}

	internal enum LoadingState : int
	{
		Loaded = 0,
		Loading = 1,
	}

	[SerializeField]
	private GameObject _panel; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<LoadingState> <ItemsLoadingState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<Condition> <RequirementBankAccountCondition>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<Condition> <RequirementNodesCondition>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<Condition> <TierCondition>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<Condition> <ItemsCondition>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private VendorTreeRequirementItemView[] <Items>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <TierConditionDescription>k__BackingField; //Field offset: 0x58
	private Nullable<Boolean> _isShown; //Field offset: 0x60

	public private VendorTreeRequirementItemView[] Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<Condition> ItemsCondition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<LoadingState> ItemsLoadingState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<Condition> RequirementBankAccountCondition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<Condition> RequirementNodesCondition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<Condition> TierCondition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> TierConditionDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public VendorTreeRequirementsView() { }

	[CompilerGenerated]
	public VendorTreeRequirementItemView[] get_Items() { }

	[CompilerGenerated]
	public EnumStateElement<Condition> get_ItemsCondition() { }

	[CompilerGenerated]
	public EnumStateElement<LoadingState> get_ItemsLoadingState() { }

	[CompilerGenerated]
	public EnumStateElement<Condition> get_RequirementBankAccountCondition() { }

	[CompilerGenerated]
	public EnumStateElement<Condition> get_RequirementNodesCondition() { }

	[CompilerGenerated]
	public EnumStateElement<Condition> get_TierCondition() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_TierConditionDescription() { }

	public void Hide() { }

	[CompilerGenerated]
	private void set_Items(VendorTreeRequirementItemView[] value) { }

	[CompilerGenerated]
	private void set_ItemsCondition(EnumStateElement<Condition> value) { }

	[CompilerGenerated]
	private void set_ItemsLoadingState(EnumStateElement<LoadingState> value) { }

	[CompilerGenerated]
	private void set_RequirementBankAccountCondition(EnumStateElement<Condition> value) { }

	[CompilerGenerated]
	private void set_RequirementNodesCondition(EnumStateElement<Condition> value) { }

	[CompilerGenerated]
	private void set_TierCondition(EnumStateElement<Condition> value) { }

	[CompilerGenerated]
	private void set_TierConditionDescription(TextLabel<Int32> value) { }

	public void Show() { }

}

