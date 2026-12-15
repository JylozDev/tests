namespace Game.Battle.Inventory;

public abstract class InventoryDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private InventoryUiView <UIView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <InventoryBorder>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<InventoryDialogType> <DialogState>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private InventoryDialogHeaderView <Header>k__BackingField; //Field offset: 0x38

	public private EnumStateElement<InventoryDialogType> DialogState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryDialogHeaderView Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform InventoryBorder
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryUiView UIView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected InventoryDialogView() { }

	[CompilerGenerated]
	public EnumStateElement<InventoryDialogType> get_DialogState() { }

	[CompilerGenerated]
	public InventoryDialogHeaderView get_Header() { }

	[CompilerGenerated]
	public RectTransform get_InventoryBorder() { }

	[CompilerGenerated]
	public InventoryUiView get_UIView() { }

	[CompilerGenerated]
	private void set_DialogState(EnumStateElement<InventoryDialogType> value) { }

	[CompilerGenerated]
	private void set_Header(InventoryDialogHeaderView value) { }

	[CompilerGenerated]
	private void set_InventoryBorder(RectTransform value) { }

	[CompilerGenerated]
	private void set_UIView(InventoryUiView value) { }

}

