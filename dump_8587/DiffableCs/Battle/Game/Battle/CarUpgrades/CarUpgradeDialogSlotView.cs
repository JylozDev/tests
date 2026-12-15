namespace Game.Battle.CarUpgrades;

public class CarUpgradeDialogSlotView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CarUpgradeType <UpgradeType>k__BackingField; //Field offset: 0x20
	public int SlotIndex; //Field offset: 0x24
	[Header("Components")]
	[SerializeField]
	private Image _icon; //Field offset: 0x28
	[SerializeField]
	private Image _emptyIcon; //Field offset: 0x30
	[SerializeField]
	private Image _glow; //Field offset: 0x38
	[SerializeField]
	private LineAndBackgroundRareView _rareView; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private DraggableItemView <DraggableItemView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private DropAreaView <DropAreaView>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private InventorySlotGlowView <InventorySlotGlowView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private SlotBlockedView <SlotBlockedView>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private SlotLockedView <SlotLockedView>k__BackingField; //Field offset: 0x70
	private bool _glowEnabled; //Field offset: 0x78
	private Sprite _itemSprite; //Field offset: 0x80
	private RarityItem _itemRarity; //Field offset: 0x88
	private bool _isShow; //Field offset: 0x8C

	public private DraggableItemView DraggableItemView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private DropAreaView DropAreaView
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

	public private PointerButtonView PointerButtonView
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

	public private CarUpgradeType UpgradeType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public CarUpgradeDialogSlotView() { }

	[CompilerGenerated]
	public DraggableItemView get_DraggableItemView() { }

	[CompilerGenerated]
	public DropAreaView get_DropAreaView() { }

	[CompilerGenerated]
	public InventorySlotGlowView get_InventorySlotGlowView() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	[CompilerGenerated]
	public SlotBlockedView get_SlotBlockedView() { }

	[CompilerGenerated]
	public SlotLockedView get_SlotLockedView() { }

	[CompilerGenerated]
	public CarUpgradeType get_UpgradeType() { }

	public void Hide() { }

	[CompilerGenerated]
	private void set_DraggableItemView(DraggableItemView value) { }

	[CompilerGenerated]
	private void set_DropAreaView(DropAreaView value) { }

	[CompilerGenerated]
	private void set_InventorySlotGlowView(InventorySlotGlowView value) { }

	[CompilerGenerated]
	private void set_PointerButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_SlotBlockedView(SlotBlockedView value) { }

	[CompilerGenerated]
	private void set_SlotLockedView(SlotLockedView value) { }

	[CompilerGenerated]
	private void set_UpgradeType(CarUpgradeType value) { }

	public void SetGlowEnable(bool enable) { }

	public void Show(Sprite sprite, RarityItem rarity) { }

}

