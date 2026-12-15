namespace Game.Global.UI.Tooltip;

public class SimpleInventoryTooltipContextAdapter : ITooltipContextAdapter
{
	private readonly InventoryItemViewDescriptions _itemViewDescriptions; //Field offset: 0x10
	protected readonly InventoryItemTypeViewDescriptions _inventoryItemTypeViewDescriptions; //Field offset: 0x18
	private bool _hideInventoryItemCost; //Field offset: 0x20
	protected InventoryItemDescription _description; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"StatName", "StatValue", "Enabled"})]
	protected readonly List<ValueTuple`3<String, String, Boolean>> _itemStatsStrings; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TooltipContextVehicle <VehicleStats>k__BackingField; //Field offset: 0x38

	public override float ArmorBar
	{
		 get { } //Length: 9
	}

	public override int ArmorSegmentCount
	{
		 get { } //Length: 38
	}

	public override string ArmorStatText
	{
		 get { } //Length: 186
	}

	public override Money Cost
	{
		 get { } //Length: 174
	}

	public override LocalizedString CostText
	{
		 get { } //Length: 27
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"current", "max"})]
	public override ValueTuple<Int32, Int32> CumulativeProgress
	{
		 get { } //Length: 3
	}

	public override LocalizedString Description
	{
		 get { } //Length: 82
	}

	public override string Durability
	{
		 get { } //Length: 3
	}

	public override FurnitureTooltipData FurnitureStats
	{
		 get { } //Length: 62
	}

	public override bool IsArmorStatActive
	{
		 get { } //Length: 29
	}

	public override bool IsCostActive
	{
		 get { } //Length: 46
	}

	public override bool IsCumulativeProgressActive
	{
		 get { } //Length: 3
	}

	public override bool IsDurabilityStatActive
	{
		 get { } //Length: 3
	}

	public override bool IsFurnitureActive
	{
		 get { } //Length: 3
	}

	public override bool IsShowBackHint
	{
		 get { } //Length: 3
	}

	public override bool IsShowSplitHint
	{
		 get { } //Length: 3
	}

	public override bool IsVehicleActive
	{
		 get { } //Length: 3
	}

	public override bool IsVehicleUpgrade
	{
		 get { } //Length: 3
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"StatName", "StatValue", "Enabled"})]
	public override IReadOnlyList<ValueTuple`3<String, String, Boolean>> ItemStatsStrings
	{
		 get { } //Length: 343
	}

	public override LocalizedString Name
	{
		 get { } //Length: 82
	}

	public override RarityItem Rarity
	{
		 get { } //Length: 26
	}

	public override string Type
	{
		 get { } //Length: 111
	}

	public override VehicleCharacteristicTooltipData UpgradeStats
	{
		 get { } //Length: 3
	}

	public override TooltipContextVehicle VehicleStats
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public override IWeaponDamage WeaponDamageDescription
	{
		 get { } //Length: 73
	}

	public SimpleInventoryTooltipContextAdapter(InventoryItemViewDescriptions itemViewDescriptions, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions) { }

	public override float get_ArmorBar() { }

	public override int get_ArmorSegmentCount() { }

	public override string get_ArmorStatText() { }

	public override Money get_Cost() { }

	public override LocalizedString get_CostText() { }

	public override ValueTuple<Int32, Int32> get_CumulativeProgress() { }

	public override LocalizedString get_Description() { }

	public override string get_Durability() { }

	public override FurnitureTooltipData get_FurnitureStats() { }

	public override bool get_IsArmorStatActive() { }

	public override bool get_IsCostActive() { }

	public override bool get_IsCumulativeProgressActive() { }

	public override bool get_IsDurabilityStatActive() { }

	public override bool get_IsFurnitureActive() { }

	public override bool get_IsShowBackHint() { }

	public override bool get_IsShowSplitHint() { }

	public override bool get_IsVehicleActive() { }

	public override bool get_IsVehicleUpgrade() { }

	public override IReadOnlyList<ValueTuple`3<String, String, Boolean>> get_ItemStatsStrings() { }

	public override LocalizedString get_Name() { }

	public override RarityItem get_Rarity() { }

	public override string get_Type() { }

	public override VehicleCharacteristicTooltipData get_UpgradeStats() { }

	[CompilerGenerated]
	public override TooltipContextVehicle get_VehicleStats() { }

	public override IWeaponDamage get_WeaponDamageDescription() { }

	public override CarUpgradesHolderTypeDescription GetCarUpgradesHolderTypeDescription() { }

	public void Set(InventoryItemDescription description, bool hideInventoryItemCost) { }

	public override bool TryGetCarUpgradeStatsModel(out CarUpgradeViewStatsModel model) { }

	public override bool TryGetRequiredAuthorityLevel(out int level) { }

	public override bool TryGetWarnings(out IText warning1, out IText warning2) { }

}

