namespace Game.Battle.Entities.Plot.VehicleBench;

public class VehicleBenchItemView : MonoBehaviour
{
	[SerializeField]
	private Image _icon; //Field offset: 0x20
	[SerializeField]
	private LineAndBackgroundRareView _rareView; //Field offset: 0x28
	[SerializeField]
	private EnumStateElement<VehicleItemType> _vehicleItemType; //Field offset: 0x30
	[SerializeField]
	private InventorySlotGlowView _slotGlowView; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private DraggableItemView <DraggableItemView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x48
	[SerializeField]
	public DropAreaView DropAreaView; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private SlotBlockedView <SlotBlockedView>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private SlotLockedView <SlotLockedView>k__BackingField; //Field offset: 0x60

	public private DraggableItemView DraggableItemView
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

	public VehicleBenchItemView() { }

	[CompilerGenerated]
	public DraggableItemView get_DraggableItemView() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	[CompilerGenerated]
	public SlotBlockedView get_SlotBlockedView() { }

	[CompilerGenerated]
	public SlotLockedView get_SlotLockedView() { }

	public void Hide() { }

	[CompilerGenerated]
	private void set_DraggableItemView(DraggableItemView value) { }

	[CompilerGenerated]
	private void set_PointerButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_SlotBlockedView(SlotBlockedView value) { }

	[CompilerGenerated]
	private void set_SlotLockedView(SlotLockedView value) { }

	public void SetGlow(bool isActive) { }

	public void SetItemState(VehicleItemType state) { }

	public void Show(Sprite sprite, RarityItem rare) { }

}

