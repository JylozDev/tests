namespace Models.References.Inventory;

public class EquipPresetDescription
{
	public static readonly List<EquipPresetDescription> Items; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly EquipPresetDescription <DevelopStartEquip>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly EquipPresetDescription <RespawnEquip>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly EquipPresetDescription <PlaytestStartEquip>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly EquipPresetDescription <PlaytestRespawnEquip>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly EquipPresetDescription <ProductionStartEquip>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly EquipPresetDescription <ProductionRespawnEquip>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static readonly EquipPresetDescription <PerformanceStartEquip>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static readonly EquipPresetDescription <PerformanceRespawnEquip>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly InventoryItemDescription <Backpack>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InventoryItemDescription <Vest>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InventoryItemDescription <Belt>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> <Pockets>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyList<InventoryItemWithAmount> <InventoryItems>k__BackingField; //Field offset: 0x30

	public InventoryItemDescription Backpack
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription Belt
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static EquipPresetDescription DevelopStartEquip
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public IReadOnlyList<InventoryItemWithAmount> InventoryItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static EquipPresetDescription PerformanceRespawnEquip
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipPresetDescription PerformanceStartEquip
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipPresetDescription PlaytestRespawnEquip
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipPresetDescription PlaytestStartEquip
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> Pockets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static EquipPresetDescription ProductionRespawnEquip
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipPresetDescription ProductionStartEquip
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipPresetDescription RespawnEquip
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public InventoryItemDescription Vest
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static EquipPresetDescription() { }

	private EquipPresetDescription(InventoryItemDescription backpack, InventoryItemDescription vest, InventoryItemDescription belt, IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> pockets, IReadOnlyList<InventoryItemWithAmount> inventoryItems) { }

	[CompilerGenerated]
	public InventoryItemDescription get_Backpack() { }

	[CompilerGenerated]
	public InventoryItemDescription get_Belt() { }

	[CompilerGenerated]
	public static EquipPresetDescription get_DevelopStartEquip() { }

	[CompilerGenerated]
	public IReadOnlyList<InventoryItemWithAmount> get_InventoryItems() { }

	[CompilerGenerated]
	public static EquipPresetDescription get_PerformanceRespawnEquip() { }

	[CompilerGenerated]
	public static EquipPresetDescription get_PerformanceStartEquip() { }

	[CompilerGenerated]
	public static EquipPresetDescription get_PlaytestRespawnEquip() { }

	[CompilerGenerated]
	public static EquipPresetDescription get_PlaytestStartEquip() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> get_Pockets() { }

	[CompilerGenerated]
	public static EquipPresetDescription get_ProductionRespawnEquip() { }

	[CompilerGenerated]
	public static EquipPresetDescription get_ProductionStartEquip() { }

	[CompilerGenerated]
	public static EquipPresetDescription get_RespawnEquip() { }

	[CompilerGenerated]
	public InventoryItemDescription get_Vest() { }

}

