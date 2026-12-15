namespace Game.Battle.Inventory;

public class QuickSlotItemView : MonoBehaviour, IItemDurabilityView, IItemSelectedView, ISlotIconView
{
	private enum SelectedStates : int
	{
		None = 0,
		Selected = 1,
		SelectedBroken = 2,
	}

	private const int _unbrokenState = 0; //Field offset: 0x0
	private const int _brokenState = 1; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemRareView <InventoryItemRareView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private InventoryIconView <InventorySlotView>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private InventoryItemDurabilityView _brokenView; //Field offset: 0x30
	[SerializeField]
	private StateGroup _state; //Field offset: 0x38
	[SerializeField]
	private Image _progress; //Field offset: 0x40
	[SerializeField]
	private RectTransform _progressRectTransform; //Field offset: 0x48
	[SerializeField]
	private StateElementBase _selectedState; //Field offset: 0x50
	[SerializeField]
	private ImageExtend _emptyIcon; //Field offset: 0x58
	[SerializeField]
	private ImageExtend _lockIcon; //Field offset: 0x60
	private Nullable<Boolean> _lockEnabled; //Field offset: 0x68
	private Nullable<Boolean> _emptyEnabled; //Field offset: 0x6A
	private bool _isBroken; //Field offset: 0x6C
	[CompilerGenerated]
	private bool <IsSelected>k__BackingField; //Field offset: 0x6D

	public private InventoryItemRareView InventoryItemRareView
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

	public private bool IsSelected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public QuickSlotItemView() { }

	private void Awake() { }

	[CompilerGenerated]
	public InventoryItemRareView get_InventoryItemRareView() { }

	[CompilerGenerated]
	public InventoryIconView get_InventorySlotView() { }

	[CompilerGenerated]
	public bool get_IsSelected() { }

	[CompilerGenerated]
	private void set_InventoryItemRareView(InventoryItemRareView value) { }

	[CompilerGenerated]
	private void set_InventorySlotView(InventoryIconView value) { }

	[CompilerGenerated]
	private void set_IsSelected(bool value) { }

	public override void SetBroken(bool value) { }

	public override void SetEmpty() { }

	public override void SetIcon() { }

	public override void SetLock() { }

	public void SetProgress(float progress) { }

	public override void SetSelected(bool value) { }

	private void UpdateColor() { }

	private void UpdateIcons(bool lockEnabled, bool emptyEnabled) { }

}

