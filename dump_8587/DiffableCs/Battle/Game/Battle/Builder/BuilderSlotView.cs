namespace Game.Battle.Builder;

public class BuilderSlotView : MonoBehaviour
{
	[SerializeField]
	private Image _icon; //Field offset: 0x20
	[SerializeField]
	private Image _emptyIcon; //Field offset: 0x28
	[SerializeField]
	private LineAndBackgroundRareView _rareView; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private DraggableItemView <DraggableItemView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private DropAreaView <DropAreaView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private InventorySlotGlowView <InventorySlotGlowView>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private SlotBlockedView <SlotBlockedView>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private SlotLockedView <SlotLockedView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <RectTransform>k__BackingField; //Field offset: 0x68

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

	public private RectTransform RectTransform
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

	public BuilderSlotView() { }

	[CompilerGenerated]
	public DraggableItemView get_DraggableItemView() { }

	[CompilerGenerated]
	public DropAreaView get_DropAreaView() { }

	[CompilerGenerated]
	public InventorySlotGlowView get_InventorySlotGlowView() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	[CompilerGenerated]
	public RectTransform get_RectTransform() { }

	[CompilerGenerated]
	public SlotBlockedView get_SlotBlockedView() { }

	[CompilerGenerated]
	public SlotLockedView get_SlotLockedView() { }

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
	private void set_RectTransform(RectTransform value) { }

	[CompilerGenerated]
	private void set_SlotBlockedView(SlotBlockedView value) { }

	[CompilerGenerated]
	private void set_SlotLockedView(SlotLockedView value) { }

	public void SetEmptyIcon(Sprite sprite) { }

	public void Show(Sprite sprite, RarityItem rare) { }

}

