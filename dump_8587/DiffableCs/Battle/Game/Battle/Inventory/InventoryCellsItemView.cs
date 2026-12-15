namespace Game.Battle.Inventory;

public class InventoryCellsItemView : MonoBehaviour, IItemCompositeView, IItemDurabilityView
{
	[CompilerGenerated]
	[SerializeField]
	private SlotBlockedView <SlotBlockedView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Блокировка с замочком, на случай если не выучен навык покупки предметов")]
	private SlotLockedView <SlotLockedView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private InventoryIconView <InventorySlotView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LineAndBackgroundRareView <RareView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private DraggableItemView <DraggableItemView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private NewContentIndicatorView <NewContentIndicatorView>k__BackingField; //Field offset: 0x50
	[SerializeField]
	private RectTransform _transform; //Field offset: 0x58
	[SerializeField]
	private RectTransform _compositeTransform; //Field offset: 0x60

	public RectTransform BackgroundParent
	{
		 get { } //Length: 5
	}

	public override RectTransform CompositeParent
	{
		 get { } //Length: 5
	}

	public private DraggableItemView DraggableItemView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryIconView InventorySlotView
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

	public private SlotBlockedView SlotBlockedView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SlotLockedView SlotLockedView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public InventoryCellsItemView() { }

	public RectTransform get_BackgroundParent() { }

	public override RectTransform get_CompositeParent() { }

	[CompilerGenerated]
	public DraggableItemView get_DraggableItemView() { }

	[CompilerGenerated]
	public InventoryIconView get_InventorySlotView() { }

	[CompilerGenerated]
	public NewContentIndicatorView get_NewContentIndicatorView() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	[CompilerGenerated]
	public LineAndBackgroundRareView get_RareView() { }

	[CompilerGenerated]
	public SlotBlockedView get_SlotBlockedView() { }

	[CompilerGenerated]
	public SlotLockedView get_SlotLockedView() { }

	public void ResetView() { }

	[CompilerGenerated]
	private void set_DraggableItemView(DraggableItemView value) { }

	[CompilerGenerated]
	private void set_InventorySlotView(InventoryIconView value) { }

	[CompilerGenerated]
	private void set_NewContentIndicatorView(NewContentIndicatorView value) { }

	[CompilerGenerated]
	private void set_PointerButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_RareView(LineAndBackgroundRareView value) { }

	[CompilerGenerated]
	private void set_SlotBlockedView(SlotBlockedView value) { }

	[CompilerGenerated]
	private void set_SlotLockedView(SlotLockedView value) { }

	public override void SetBroken(bool value) { }

	public void SetPosition(Vector2 position) { }

	public void SetSize(Vector2 size) { }

}

