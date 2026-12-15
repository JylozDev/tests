namespace Game.Battle.UiUpdater;

public class InventoryTooltipContextAdapter : ITooltipContextAdapter
{
	private IItemMoveContext _context; //Field offset: 0x10
	private InventoryItemDescription _copUpgradeInventoryItem; //Field offset: 0x18
	private readonly InventoryItemViewDescriptions _itemViewDescriptions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x30
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x38
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x40
	private readonly HelicopterViewDescriptions _helicopterViewDescriptions; //Field offset: 0x48
	private readonly CurrentInventoryModel _currentInventoryModel; //Field offset: 0x50
	private readonly SettlementBonusModel _settlementBonusModel; //Field offset: 0x58
	private readonly Text<Int32> _lockOnLocationHint; //Field offset: 0x60
	private readonly Text<Int32> _lockOnLocationHintShirt; //Field offset: 0x68
	private readonly Text _lockByVendorHint; //Field offset: 0x70
	private readonly RealmVersion _realmVersion; //Field offset: 0x78
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"StatName", "StatValue", "Enabled"})]
	private readonly List<ValueTuple`3<String, String, Boolean>> _itemStatsStrings; //Field offset: 0x80

	public override float ArmorBar
	{
		 get { } //Length: 272
	}

	public override int ArmorSegmentCount
	{
		 get { } //Length: 160
	}

	public override string ArmorStatText
	{
		 get { } //Length: 365
	}

	public override Money Cost
	{
		 get { } //Length: 726
	}

	public override LocalizedString CostText
	{
		 get { } //Length: 177
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"current", "max"})]
	public override ValueTuple<Int32, Int32> CumulativeProgress
	{
		 get { } //Length: 216
	}

	public override LocalizedString Description
	{
		 get { } //Length: 162
	}

	public override string Durability
	{
		 get { } //Length: 387
	}

	public override FurnitureTooltipData FurnitureStats
	{
		 get { } //Length: 114
	}

	public override bool IsArmorStatActive
	{
		 get { } //Length: 155
	}

	public override bool IsCostActive
	{
		 get { } //Length: 645
	}

	public override bool IsCumulativeProgressActive
	{
		 get { } //Length: 119
	}

	public override bool IsDurabilityStatActive
	{
		 get { } //Length: 149
	}

	public override bool IsFurnitureActive
	{
		 get { } //Length: 117
	}

	public override bool IsShowBackHint
	{
		 get { } //Length: 3
	}

	public override bool IsShowSplitHint
	{
		 get { } //Length: 332
	}

	public override bool IsVehicleActive
	{
		 get { } //Length: 195
	}

	public override bool IsVehicleUpgrade
	{
		 get { } //Length: 117
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"StatName", "StatValue", "Enabled"})]
	public override IReadOnlyList<ValueTuple`3<String, String, Boolean>> ItemStatsStrings
	{
		 get { } //Length: 686
	}

	public override LocalizedString Name
	{
		 get { } //Length: 150
	}

	public override RarityItem Rarity
	{
		 get { } //Length: 113
	}

	public override string Type
	{
		 get { } //Length: 201
	}

	public override VehicleCharacteristicTooltipData UpgradeStats
	{
		 get { } //Length: 114
	}

	public override TooltipContextVehicle VehicleStats
	{
		 get { } //Length: 164
	}

	public override IWeaponDamage WeaponDamageDescription
	{
		 get { } //Length: 193
	}

	public InventoryTooltipContextAdapter(IBattleEntitiesModel battleEntitiesModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, CurrentInventoryModel currentInventoryModel, SettlementBonusModel settlementBonusModel, RealmVersion realmVersion) { }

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

	public void GetLocationLockLevelHint(out bool isLocked, out int locationLevel) { }

	public void Set(IItemMoveContext context) { }

	public override bool TryGetCarUpgradeStatsModel(out CarUpgradeViewStatsModel model) { }

	public override bool TryGetRequiredAuthorityLevel(out int level) { }

	public override bool TryGetWarnings(out IText warning1, out IText warning2) { }

}

