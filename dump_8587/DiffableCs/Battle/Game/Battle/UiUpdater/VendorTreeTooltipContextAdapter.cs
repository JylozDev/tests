namespace Game.Battle.UiUpdater;

public class VendorTreeTooltipContextAdapter : ITooltipContextAdapter
{
	private VendorTreeNodeDescription _description; //Field offset: 0x10
	private readonly InventoryItemViewDescriptions _itemViewDescriptions; //Field offset: 0x18
	private readonly BattleModeDescription _battleMode; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x30
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x38
	private readonly SettlementBonusModel _settlementBonusModel; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x50
	private readonly HelicopterViewDescriptions _helicopterViewDescriptions; //Field offset: 0x58
	private readonly VendorTreeNodeViewDescriptionsVersions _vendorTreeNodeViewDescriptionsVersions; //Field offset: 0x60
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"StatName", "StatValue", "Enabled"})]
	private readonly List<ValueTuple`3<String, String, Boolean>> _itemStatsStrings; //Field offset: 0x68

	public override float ArmorBar
	{
		 get { } //Length: 9
	}

	public override int ArmorSegmentCount
	{
		 get { } //Length: 53
	}

	public override string ArmorStatText
	{
		 get { } //Length: 153
	}

	public override Money Cost
	{
		 get { } //Length: 402
	}

	public override LocalizedString CostText
	{
		 get { } //Length: 36
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"current", "max"})]
	public override ValueTuple<Int32, Int32> CumulativeProgress
	{
		 get { } //Length: 3
	}

	public override LocalizedString Description
	{
		 get { } //Length: 109
	}

	public override string Durability
	{
		 get { } //Length: 178
	}

	public override FurnitureTooltipData FurnitureStats
	{
		 get { } //Length: 39
	}

	public override bool IsArmorStatActive
	{
		 get { } //Length: 44
	}

	public override bool IsCostActive
	{
		 get { } //Length: 3
	}

	public override bool IsCumulativeProgressActive
	{
		 get { } //Length: 3
	}

	public override bool IsDurabilityStatActive
	{
		 get { } //Length: 42
	}

	public override bool IsFurnitureActive
	{
		 get { } //Length: 42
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
		 get { } //Length: 93
	}

	public override bool IsVehicleUpgrade
	{
		 get { } //Length: 42
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"StatName", "StatValue", "Enabled"})]
	public override IReadOnlyList<ValueTuple`3<String, String, Boolean>> ItemStatsStrings
	{
		 get { } //Length: 420
	}

	public override LocalizedString Name
	{
		 get { } //Length: 109
	}

	public override RarityItem Rarity
	{
		 get { } //Length: 38
	}

	public override string Type
	{
		 get { } //Length: 148
	}

	public override VehicleCharacteristicTooltipData UpgradeStats
	{
		 get { } //Length: 39
	}

	public override TooltipContextVehicle VehicleStats
	{
		 get { } //Length: 95
	}

	public override IWeaponDamage WeaponDamageDescription
	{
		 get { } //Length: 103
	}

	public VendorTreeTooltipContextAdapter(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, SettlementBonusModel settlementBonusModel, INow now) { }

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

	public override TooltipContextVehicle get_VehicleStats() { }

	public override IWeaponDamage get_WeaponDamageDescription() { }

	public override CarUpgradesHolderTypeDescription GetCarUpgradesHolderTypeDescription() { }

	public void Set(VendorTreeNodeDescription description) { }

	public override bool TryGetCarUpgradeStatsModel(out CarUpgradeViewStatsModel model) { }

	public override bool TryGetRequiredAuthorityLevel(out int level) { }

	public override bool TryGetWarnings(out IText warning1, out IText warning2) { }

}

