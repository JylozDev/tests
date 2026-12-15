namespace Models.References.Realm;

public class RealmMapVersionComputedConfig
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public Dictionary<SectorDescription, HashSet`1<SectorDescription>> sectors; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal IReadOnlyDictionary<SectorDescription, HashSet`1<SectorDescription>> <BuildSectorsConfig>b__0() { }

	}

	[CompilerGenerated]
	private readonly IReadOnlyDictionary<SectorDescription, SectorParams> <SectorParams>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<TierDescription, TierParams> <TierParams>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<SettlementBuildingDescription, SettlementBuildingParams> <SettlementBuildingParams>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly RealmSectorsConfig <SectorsConfig>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<SectorDescription, IReadOnlyDictionary`2<SettlementDescription, IReadOnlyList`1<SettlementBuildingBonusDescription>>> <SettlementBonuses>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<TierDescription, InventoryItemsPrice> <PlotWithBuildingItemsPrices>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<TierDescription, InventoryItemsPrice> <SettlementWithBuildingItemsPrices>k__BackingField; //Field offset: 0x40

	public IReadOnlyDictionary<TierDescription, InventoryItemsPrice> PlotWithBuildingItemsPrices
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<SectorDescription, SectorParams> SectorParams
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmSectorsConfig SectorsConfig
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<SectorDescription, IReadOnlyDictionary`2<SettlementDescription, IReadOnlyList`1<SettlementBuildingBonusDescription>>> SettlementBonuses
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<SettlementBuildingDescription, SettlementBuildingParams> SettlementBuildingParams
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<TierDescription, InventoryItemsPrice> SettlementWithBuildingItemsPrices
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<TierDescription, TierParams> TierParams
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmMapVersionComputedConfig(Dictionary<SectorDescription, SectorParams> sectorParams, Dictionary<TierDescription, TierParams> tierParams, Dictionary<SettlementBuildingDescription, SettlementBuildingParams> settlementBuildingParams, Dictionary<SectorDescription, IReadOnlyList`1<SectorDescription>> sectorNeighbours) { }

	private static IReadOnlyDictionary<TierDescription, InventoryItemsPrice> BuildPlotWithBuildingItemsPrices(Dictionary<TierDescription, TierParams> tierParams) { }

	private static RealmSectorsConfig BuildSectorsConfig(Dictionary<SectorDescription, IReadOnlyList`1<SectorDescription>> sectorNeighbours) { }

	private static IReadOnlyDictionary<SectorDescription, IReadOnlyDictionary`2<SettlementDescription, IReadOnlyList`1<SettlementBuildingBonusDescription>>> BuildSettlementBonuses(Dictionary<SectorDescription, SectorParams> sectorParams, Dictionary<SettlementBuildingDescription, SettlementBuildingParams> settlementBuildingParams) { }

	private static IReadOnlyDictionary<TierDescription, InventoryItemsPrice> BuildSettlementWithBuildingItemsPrices(Dictionary<TierDescription, TierParams> tierParams) { }

	[CompilerGenerated]
	public IReadOnlyDictionary<TierDescription, InventoryItemsPrice> get_PlotWithBuildingItemsPrices() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<SectorDescription, SectorParams> get_SectorParams() { }

	[CompilerGenerated]
	public RealmSectorsConfig get_SectorsConfig() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<SectorDescription, IReadOnlyDictionary`2<SettlementDescription, IReadOnlyList`1<SettlementBuildingBonusDescription>>> get_SettlementBonuses() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<SettlementBuildingDescription, SettlementBuildingParams> get_SettlementBuildingParams() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<TierDescription, InventoryItemsPrice> get_SettlementWithBuildingItemsPrices() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<TierDescription, TierParams> get_TierParams() { }

}

