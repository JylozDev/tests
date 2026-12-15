namespace Game.Battle.Inventory.Reveal.Views;

public class InventoryCellsRevealView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _selfRectTransform; //Field offset: 0x20
	[SerializeField]
	private Image _background; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemScanFxView <ScanFxView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemIconRevealFxView <IconRevealFxView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemCellShineFxView <ShineFxView>k__BackingField; //Field offset: 0x40

	public private InventoryItemIconRevealFxView IconRevealFxView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryItemScanFxView ScanFxView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryItemCellShineFxView ShineFxView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public InventoryCellsRevealView() { }

	[CompilerGenerated]
	public InventoryItemIconRevealFxView get_IconRevealFxView() { }

	[CompilerGenerated]
	public InventoryItemScanFxView get_ScanFxView() { }

	[CompilerGenerated]
	public InventoryItemCellShineFxView get_ShineFxView() { }

	public void HideBackground() { }

	public void PreparePreview(InventoryRevealViewDescriptions viewDescriptions, RevealViewDescription viewDescription) { }

	[CompilerGenerated]
	private void set_IconRevealFxView(InventoryItemIconRevealFxView value) { }

	[CompilerGenerated]
	private void set_ScanFxView(InventoryItemScanFxView value) { }

	[CompilerGenerated]
	private void set_ShineFxView(InventoryItemCellShineFxView value) { }

	public void SetTransform(Vector2 position, Vector2 size) { }

	public void ShowBackground(Sprite sprite, PaletteColor color) { }

}

