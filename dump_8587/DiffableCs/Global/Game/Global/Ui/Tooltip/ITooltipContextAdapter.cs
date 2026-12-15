namespace Game.Global.UI.Tooltip;

public interface ITooltipContextAdapter
{

	public float ArmorBar
	{
		 get { } //Length: 0
	}

	public int ArmorSegmentCount
	{
		 get { } //Length: 0
	}

	public string ArmorStatText
	{
		 get { } //Length: 0
	}

	public Money Cost
	{
		 get { } //Length: 0
	}

	public LocalizedString CostText
	{
		 get { } //Length: 0
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"current", "max"})]
	public ValueTuple<Int32, Int32> CumulativeProgress
	{
		 get { } //Length: 0
	}

	public LocalizedString Description
	{
		 get { } //Length: 0
	}

	public string Durability
	{
		 get { } //Length: 0
	}

	public FurnitureTooltipData FurnitureStats
	{
		 get { } //Length: 0
	}

	public bool IsArmorStatActive
	{
		 get { } //Length: 0
	}

	public bool IsCostActive
	{
		 get { } //Length: 0
	}

	public bool IsCumulativeProgressActive
	{
		 get { } //Length: 0
	}

	public bool IsDurabilityStatActive
	{
		 get { } //Length: 0
	}

	public bool IsFurnitureActive
	{
		 get { } //Length: 0
	}

	public bool IsShowBackHint
	{
		 get { } //Length: 0
	}

	public bool IsShowSplitHint
	{
		 get { } //Length: 0
	}

	public bool IsVehicleActive
	{
		 get { } //Length: 0
	}

	public bool IsVehicleUpgrade
	{
		 get { } //Length: 0
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"StatName", "StatValue", "Enabled"})]
	public IReadOnlyList<ValueTuple`3<String, String, Boolean>> ItemStatsStrings
	{
		 get { } //Length: 0
	}

	public LocalizedString Name
	{
		 get { } //Length: 0
	}

	public RarityItem Rarity
	{
		 get { } //Length: 0
	}

	public string Type
	{
		 get { } //Length: 0
	}

	public VehicleCharacteristicTooltipData UpgradeStats
	{
		 get { } //Length: 0
	}

	public TooltipContextVehicle VehicleStats
	{
		 get { } //Length: 0
	}

	public IWeaponDamage WeaponDamageDescription
	{
		 get { } //Length: 0
	}

	public float get_ArmorBar() { }

	public int get_ArmorSegmentCount() { }

	public string get_ArmorStatText() { }

	public Money get_Cost() { }

	public LocalizedString get_CostText() { }

	public ValueTuple<Int32, Int32> get_CumulativeProgress() { }

	public LocalizedString get_Description() { }

	public string get_Durability() { }

	public FurnitureTooltipData get_FurnitureStats() { }

	public bool get_IsArmorStatActive() { }

	public bool get_IsCostActive() { }

	public bool get_IsCumulativeProgressActive() { }

	public bool get_IsDurabilityStatActive() { }

	public bool get_IsFurnitureActive() { }

	public bool get_IsShowBackHint() { }

	public bool get_IsShowSplitHint() { }

	public bool get_IsVehicleActive() { }

	public bool get_IsVehicleUpgrade() { }

	public IReadOnlyList<ValueTuple`3<String, String, Boolean>> get_ItemStatsStrings() { }

	public LocalizedString get_Name() { }

	public RarityItem get_Rarity() { }

	public string get_Type() { }

	public VehicleCharacteristicTooltipData get_UpgradeStats() { }

	public TooltipContextVehicle get_VehicleStats() { }

	public IWeaponDamage get_WeaponDamageDescription() { }

	public CarUpgradesHolderTypeDescription GetCarUpgradesHolderTypeDescription() { }

	public bool TryGetCarUpgradeStatsModel(out CarUpgradeViewStatsModel model) { }

	public bool TryGetRequiredAuthorityLevel(out int level) { }

	public bool TryGetWarnings(out IText warning1, out IText warning2) { }

}

