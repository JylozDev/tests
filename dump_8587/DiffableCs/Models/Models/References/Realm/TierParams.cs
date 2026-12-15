namespace Models.References.Realm;

[BinarySerializable]
public class TierParams
{
	[CompilerGenerated]
	private readonly bool <IsEnabled>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <SectorSettlementsCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <ClanBattleBetMinAmount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <LaunderingDirtyCashPerPeriodModifier>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly bool <CanBuySettlement>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <SettlementOwnerTaxBonusFrom>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <SettlementOwnerTaxBonusTo>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <SettlementWithoutOwnerTax>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <SettlementWithOwnerTax>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <SettlementPurchaseTax>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <SectorWithOwnerTax>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<InventoryItemsPriceDescription> <PlotPriceFunc>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<InventoryItemsPriceDescription> <SettlementPriceFunc>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Func<InventoryItemsPriceDescription> <BuildingPriceForSettlementFunc>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Func<InventoryItemsPriceDescription> <BuildingPriceForPlotFunc>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Func<InventoryItemsPriceDescription> <LocalMovePlotPriceFunc>k__BackingField; //Field offset: 0x60

	public InventoryItemsPriceDescription BuildingPriceForPlot
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemsPriceDescription> BuildingPriceForPlotFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemsPriceDescription BuildingPriceForSettlement
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemsPriceDescription> BuildingPriceForSettlementFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanBuySettlement
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ClanBattleBetMinAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float LaunderingDirtyCashPerPeriodModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public InventoryItemsPriceDescription LocalMovePlotPrice
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemsPriceDescription> LocalMovePlotPriceFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemsPriceDescription PlotPrice
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemsPriceDescription> PlotPriceFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SectorSettlementsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float SectorWithOwnerTax
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int SettlementOwnerTaxBonusFrom
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int SettlementOwnerTaxBonusTo
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InventoryItemsPriceDescription SettlementPrice
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemsPriceDescription> SettlementPriceFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SettlementPurchaseTax
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SettlementWithoutOwnerTax
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SettlementWithOwnerTax
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public TierParams(bool isEnabled, int sectorSettlementsCount, int clanBattleBetMinAmount, float launderingDirtyCashPerPeriodModifier, bool canBuySettlement, int settlementOwnerTaxBonusFrom, int settlementOwnerTaxBonusTo, float settlementWithoutOwnerTax, float settlementWithOwnerTax, float settlementPurchaseTax, float sectorWithOwnerTax, Func<InventoryItemsPriceDescription> plotPriceFunc, Func<InventoryItemsPriceDescription> buildingPriceForPlotFunc, Func<InventoryItemsPriceDescription> settlementPriceFunc, Func<InventoryItemsPriceDescription> buildingPriceForSettlementFunc, Func<InventoryItemsPriceDescription> localMovePlotPriceFunc) { }

	public InventoryItemsPriceDescription get_BuildingPriceForPlot() { }

	[CompilerGenerated]
	public Func<InventoryItemsPriceDescription> get_BuildingPriceForPlotFunc() { }

	public InventoryItemsPriceDescription get_BuildingPriceForSettlement() { }

	[CompilerGenerated]
	public Func<InventoryItemsPriceDescription> get_BuildingPriceForSettlementFunc() { }

	[CompilerGenerated]
	public bool get_CanBuySettlement() { }

	[CompilerGenerated]
	public int get_ClanBattleBetMinAmount() { }

	[CompilerGenerated]
	public bool get_IsEnabled() { }

	[CompilerGenerated]
	public float get_LaunderingDirtyCashPerPeriodModifier() { }

	public InventoryItemsPriceDescription get_LocalMovePlotPrice() { }

	[CompilerGenerated]
	public Func<InventoryItemsPriceDescription> get_LocalMovePlotPriceFunc() { }

	public InventoryItemsPriceDescription get_PlotPrice() { }

	[CompilerGenerated]
	public Func<InventoryItemsPriceDescription> get_PlotPriceFunc() { }

	[CompilerGenerated]
	public int get_SectorSettlementsCount() { }

	[CompilerGenerated]
	public float get_SectorWithOwnerTax() { }

	[CompilerGenerated]
	public int get_SettlementOwnerTaxBonusFrom() { }

	[CompilerGenerated]
	public int get_SettlementOwnerTaxBonusTo() { }

	public InventoryItemsPriceDescription get_SettlementPrice() { }

	[CompilerGenerated]
	public Func<InventoryItemsPriceDescription> get_SettlementPriceFunc() { }

	[CompilerGenerated]
	public float get_SettlementPurchaseTax() { }

	[CompilerGenerated]
	public float get_SettlementWithoutOwnerTax() { }

	[CompilerGenerated]
	public float get_SettlementWithOwnerTax() { }

}

