namespace Game.Battle.VendorTree;

public class VendorTreeItemView : MonoBehaviour
{
	internal enum ItemType : int
	{
		Default = 0,
		Weapon = 1,
		Handgun = 2,
	}

	internal enum TierState : int
	{
		HasTier = 0,
		Empty = 1,
	}

	internal enum UnlockState : int
	{
		Locked = 0,
		Available = 1,
		Passed = 2,
		BlockedByImprisonmentYears = 3,
	}

	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private InventoryIconView <Icon>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private InventorySlotGlowView <Selection>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<UnlockState> <IconState>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ItemType> <TypeState>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<TierState> <TierStateElement>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <TopPort>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <BottomPort>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Tier>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private NewContentIndicatorView <NewIndicator>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private float <TooltipMarginScale>k__BackingField; //Field offset: 0x70
	private RectTransform _rectTransform; //Field offset: 0x78

	public private RectTransform BottomPort
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryIconView Icon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<UnlockState> IconState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NewContentIndicatorView NewIndicator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RectTransform RectTransform
	{
		 get { } //Length: 122
	}

	public private InventorySlotGlowView Selection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent Tier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<TierState> TierStateElement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float TooltipMarginScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private RectTransform TopPort
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ItemType> TypeState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public VendorTreeItemView() { }

	[CompilerGenerated]
	public RectTransform get_BottomPort() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	public InventoryIconView get_Icon() { }

	[CompilerGenerated]
	public EnumStateElement<UnlockState> get_IconState() { }

	[CompilerGenerated]
	public NewContentIndicatorView get_NewIndicator() { }

	public RectTransform get_RectTransform() { }

	[CompilerGenerated]
	public InventorySlotGlowView get_Selection() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_Tier() { }

	[CompilerGenerated]
	public EnumStateElement<TierState> get_TierStateElement() { }

	[CompilerGenerated]
	public float get_TooltipMarginScale() { }

	[CompilerGenerated]
	public RectTransform get_TopPort() { }

	[CompilerGenerated]
	public EnumStateElement<ItemType> get_TypeState() { }

	[CompilerGenerated]
	private void set_BottomPort(RectTransform value) { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Icon(InventoryIconView value) { }

	[CompilerGenerated]
	private void set_IconState(EnumStateElement<UnlockState> value) { }

	[CompilerGenerated]
	private void set_NewIndicator(NewContentIndicatorView value) { }

	[CompilerGenerated]
	private void set_Selection(InventorySlotGlowView value) { }

	[CompilerGenerated]
	private void set_Tier(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_TierStateElement(EnumStateElement<TierState> value) { }

	[CompilerGenerated]
	private void set_TooltipMarginScale(float value) { }

	[CompilerGenerated]
	private void set_TopPort(RectTransform value) { }

	[CompilerGenerated]
	private void set_TypeState(EnumStateElement<ItemType> value) { }

}

