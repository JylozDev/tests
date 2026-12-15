namespace Game.Battle.Inventory;

public class InventoryItemView : MonoBehaviour, IItemCompositeView, IItemDurabilityView
{
	[CompilerGenerated]
	[SerializeField]
	private DraggableItemView <DraggableItemView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private InventorySlotGlowView <InventorySlotGlowView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private SlotBlockedView <SlotBlockedView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Блокировка с замочком")]
	private SlotLockedView <SlotLockedView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private InventoryIconView <InventorySlotView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LineAndBackgroundRareView <RareView>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private EquipSlotView <EquipSlotView>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private PointerMoveView <PointerMoveView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <BackgroundParent>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <CompositeParent>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemDelayLockView <DelayLockView>k__BackingField; //Field offset: 0x78
	[SerializeField]
	private GraphicsPalette _backgroundPalette; //Field offset: 0x80
	[SerializeField]
	private ColorStyleViewDescription _colorStyle; //Field offset: 0x88

	public private RectTransform BackgroundParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override RectTransform CompositeParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryItemDelayLockView DelayLockView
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

	public private EquipSlotView EquipSlotView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventorySlotGlowView InventorySlotGlowView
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

	public private PointerButtonView PointerButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PointerMoveView PointerMoveView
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

	public InventoryItemView() { }

	[CompilerGenerated]
	public RectTransform get_BackgroundParent() { }

	[CompilerGenerated]
	public override RectTransform get_CompositeParent() { }

	[CompilerGenerated]
	public InventoryItemDelayLockView get_DelayLockView() { }

	[CompilerGenerated]
	public DraggableItemView get_DraggableItemView() { }

	[CompilerGenerated]
	public EquipSlotView get_EquipSlotView() { }

	[CompilerGenerated]
	public InventorySlotGlowView get_InventorySlotGlowView() { }

	[CompilerGenerated]
	public InventoryIconView get_InventorySlotView() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	[CompilerGenerated]
	public PointerMoveView get_PointerMoveView() { }

	[CompilerGenerated]
	public LineAndBackgroundRareView get_RareView() { }

	[CompilerGenerated]
	public SlotBlockedView get_SlotBlockedView() { }

	[CompilerGenerated]
	public SlotLockedView get_SlotLockedView() { }

	public void ResetView() { }

	[CompilerGenerated]
	private void set_BackgroundParent(RectTransform value) { }

	[CompilerGenerated]
	private void set_CompositeParent(RectTransform value) { }

	[CompilerGenerated]
	private void set_DelayLockView(InventoryItemDelayLockView value) { }

	[CompilerGenerated]
	private void set_DraggableItemView(DraggableItemView value) { }

	[CompilerGenerated]
	private void set_EquipSlotView(EquipSlotView value) { }

	[CompilerGenerated]
	private void set_InventorySlotGlowView(InventorySlotGlowView value) { }

	[CompilerGenerated]
	private void set_InventorySlotView(InventoryIconView value) { }

	[CompilerGenerated]
	private void set_PointerButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_PointerMoveView(PointerMoveView value) { }

	[CompilerGenerated]
	private void set_RareView(LineAndBackgroundRareView value) { }

	[CompilerGenerated]
	private void set_SlotBlockedView(SlotBlockedView value) { }

	[CompilerGenerated]
	private void set_SlotLockedView(SlotLockedView value) { }

	public override void SetBroken(bool value) { }

}

