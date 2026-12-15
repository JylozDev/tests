namespace Game.Global.BattlePass;

public class BattlePassRewardView : MonoBehaviour
{
	internal enum IconFitState : int
	{
		Native = 0,
		Small = 1,
		Normal = 2,
		Big = 3,
	}

	internal enum RewardState : int
	{
		Available = 0,
		Locked = 1,
		Obtained = 2,
	}

	internal enum SizeState : int
	{
		Size1x1 = 0,
		Size1x2 = 1,
	}

	[SerializeField]
	private ImageExtend _icon; //Field offset: 0x20
	[SerializeField]
	private GameObject _highlight; //Field offset: 0x28
	[SerializeField]
	private GameObject _loadingIndicator; //Field offset: 0x30
	[SerializeField]
	private EnumStateElement<IconFitState> _iconFit; //Field offset: 0x38
	[SerializeField]
	private GameObject _price; //Field offset: 0x40
	[SerializeField]
	private TextLabel<Money> _priceLabel; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LineAndBackgroundRareView <Rarity>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemCountView <Count>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<RewardState> <RewardStateValue>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<SizeState> <SizeStateValue>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private ChosenCompositeButtonView <Button>k__BackingField; //Field offset: 0x70
	private Nullable<Boolean> _enabled; //Field offset: 0x78

	public private ChosenCompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryItemCountView Count
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LineAndBackgroundRareView Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RewardState> RewardStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<SizeState> SizeStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattlePassRewardView() { }

	[CompilerGenerated]
	public ChosenCompositeButtonView get_Button() { }

	[CompilerGenerated]
	public InventoryItemCountView get_Count() { }

	[CompilerGenerated]
	public LineAndBackgroundRareView get_Rarity() { }

	[CompilerGenerated]
	public EnumStateElement<RewardState> get_RewardStateValue() { }

	[CompilerGenerated]
	public EnumStateElement<SizeState> get_SizeStateValue() { }

	public void HidePrice() { }

	[CompilerGenerated]
	private void set_Button(ChosenCompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Count(InventoryItemCountView value) { }

	[CompilerGenerated]
	private void set_Rarity(LineAndBackgroundRareView value) { }

	[CompilerGenerated]
	private void set_RewardStateValue(EnumStateElement<RewardState> value) { }

	[CompilerGenerated]
	private void set_SizeStateValue(EnumStateElement<SizeState> value) { }

	public void SetEmpty() { }

	public void SetHighlighted(bool isHighlighted) { }

	public void SetIcon(Sprite sprite) { }

	public void SetIconFit(IconFitState fit) { }

	public void SetPrice(Money price) { }

	public void SetSelected(bool isSelected) { }

	private void UpdateEnabled(bool value) { }

}

