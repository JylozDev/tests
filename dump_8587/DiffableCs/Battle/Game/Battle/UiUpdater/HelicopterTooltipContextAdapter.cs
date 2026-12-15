namespace Game.Battle.UiUpdater;

public class HelicopterTooltipContextAdapter : ITooltipContextAdapter
{
	private HelicopterDescription _description; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private readonly HelicopterViewDescriptions _helicopterViewDescriptions; //Field offset: 0x20
	private readonly HelicopterSkinViewDescriptions _helicopterSkinViewDescriptions; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Money <Cost>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"current", "max"})]
	private readonly ValueTuple<Int32, Int32> <CumulativeProgress>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private TooltipContextVehicle <VehicleStats>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly VehicleCharacteristicTooltipData <UpgradeStats>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"StatName", "StatValue", "Enabled"})]
	private readonly IReadOnlyList<ValueTuple`3<String, String, Boolean>> <ItemStatsStrings>k__BackingField; //Field offset: 0x80

	public override float ArmorBar
	{
		 get { } //Length: 4
	}

	public override int ArmorSegmentCount
	{
		 get { } //Length: 3
	}

	public override string ArmorStatText
	{
		 get { } //Length: 3
	}

	public override Money Cost
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public override LocalizedString CostText
	{
		 get { } //Length: 3
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"current", "max"})]
	public override ValueTuple<Int32, Int32> CumulativeProgress
	{
		[CompilerGenerated]
		 get { } //Length: 5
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
		 get { } //Length: 3
	}

	public override bool IsArmorStatActive
	{
		 get { } //Length: 3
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
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override LocalizedString Name
	{
		 get { } //Length: 82
	}

	public override RarityItem Rarity
	{
		 get { } //Length: 81
	}

	public override string Type
	{
		 get { } //Length: 112
	}

	public override VehicleCharacteristicTooltipData UpgradeStats
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private override TooltipContextVehicle VehicleStats
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 26
	}

	public override IWeaponDamage WeaponDamageDescription
	{
		 get { } //Length: 3
	}

	public HelicopterTooltipContextAdapter(GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent) { }

	public override float get_ArmorBar() { }

	public override int get_ArmorSegmentCount() { }

	public override string get_ArmorStatText() { }

	[CompilerGenerated]
	public override Money get_Cost() { }

	public override LocalizedString get_CostText() { }

	[CompilerGenerated]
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

	[CompilerGenerated]
	public override IReadOnlyList<ValueTuple`3<String, String, Boolean>> get_ItemStatsStrings() { }

	public override LocalizedString get_Name() { }

	public override RarityItem get_Rarity() { }

	public override string get_Type() { }

	[CompilerGenerated]
	public override VehicleCharacteristicTooltipData get_UpgradeStats() { }

	[CompilerGenerated]
	public override TooltipContextVehicle get_VehicleStats() { }

	public override IWeaponDamage get_WeaponDamageDescription() { }

	public override CarUpgradesHolderTypeDescription GetCarUpgradesHolderTypeDescription() { }

	public void Set(HelicopterDescription description, VehicleTooltipOptions options = 0) { }

	[CompilerGenerated]
	private void set_VehicleStats(TooltipContextVehicle value) { }

	public override bool TryGetCarUpgradeStatsModel(out CarUpgradeViewStatsModel model) { }

	public override bool TryGetRequiredAuthorityLevel(out int level) { }

	public override bool TryGetWarnings(out IText warning1, out IText warning2) { }

}

