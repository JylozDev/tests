namespace Game.Battle.Laptop.ShopBuy;

public class TraderCardView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private InventoryIconView <IconView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LineAndBackgroundRareView <RareView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemCostView <CostView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private DraggableItemView <DraggableItemView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private NewContentIndicatorView <NewContentIndicatorView>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private EnumStateElement<TraderCardState> _state; //Field offset: 0x50
	[SerializeField]
	private TextLabel<Money> _unlockPrice; //Field offset: 0x58
	[SerializeField]
	private ImageExtend _icon; //Field offset: 0x60
	[SerializeField]
	private Material _lockedIconMaterial; //Field offset: 0x68
	[SerializeField]
	private RectTransform _compositeTransform; //Field offset: 0x70
	[SerializeField]
	private Image _miniGrid; //Field offset: 0x78

	public RectTransform BackgroundParent
	{
		 get { } //Length: 87
	}

	public RectTransform CompositeParent
	{
		 get { } //Length: 5
	}

	public private InventoryItemCostView CostView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private DraggableItemView DraggableItemView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryIconView IconView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NewContentIndicatorView NewContentIndicatorView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PointerButtonView PointerButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LineAndBackgroundRareView RareView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TraderCardView() { }

	public RectTransform get_BackgroundParent() { }

	public RectTransform get_CompositeParent() { }

	[CompilerGenerated]
	public InventoryItemCostView get_CostView() { }

	[CompilerGenerated]
	public DraggableItemView get_DraggableItemView() { }

	[CompilerGenerated]
	public InventoryIconView get_IconView() { }

	[CompilerGenerated]
	public NewContentIndicatorView get_NewContentIndicatorView() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	[CompilerGenerated]
	public LineAndBackgroundRareView get_RareView() { }

	public void ResetView() { }

	[CompilerGenerated]
	private void set_CostView(InventoryItemCostView value) { }

	[CompilerGenerated]
	private void set_DraggableItemView(DraggableItemView value) { }

	[CompilerGenerated]
	private void set_IconView(InventoryIconView value) { }

	[CompilerGenerated]
	private void set_NewContentIndicatorView(NewContentIndicatorView value) { }

	[CompilerGenerated]
	private void set_PointerButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_RareView(LineAndBackgroundRareView value) { }

	public void SetRect(Vector2 position, Vector2 size) { }

	public void SetSize(InventoryItemCellsSize size) { }

	public void SetState(TraderCardState state) { }

	public void SetUnlockPrice(Money price) { }

}

