namespace Models.References.Realm;

[BinarySerializable]
public class TierWithParams
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public InventoryItemsPriceDescription plotPrice; //Field offset: 0x10
		public InventoryItemsPriceDescription buildingPriceForPlot; //Field offset: 0x18
		public InventoryItemsPriceDescription settlementPrice; //Field offset: 0x20
		public InventoryItemsPriceDescription buildingPriceForSettlement; //Field offset: 0x28
		public InventoryItemsPriceDescription localMovePlotPrice; //Field offset: 0x30
		public TierDescription tier; //Field offset: 0x38

		public <>c__DisplayClass9_0() { }

		internal InventoryItemsPriceDescription <New>b__0() { }

		internal InventoryItemsPriceDescription <New>b__1() { }

		internal InventoryItemsPriceDescription <New>b__2() { }

		internal InventoryItemsPriceDescription <New>b__3() { }

		internal InventoryItemsPriceDescription <New>b__4() { }

		internal TierDescription <New>b__5() { }

	}

	[CompilerGenerated]
	private readonly Func<TierDescription> <TierFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TierParams <TierParams>k__BackingField; //Field offset: 0x18

	public TierDescription Tier
	{
		 get { } //Length: 37
	}

	public Func<TierDescription> TierFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TierParams TierParams
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TierWithParams(Func<TierDescription> tierFunc, TierParams tierParams) { }

	public TierDescription get_Tier() { }

	[CompilerGenerated]
	public Func<TierDescription> get_TierFunc() { }

	[CompilerGenerated]
	public TierParams get_TierParams() { }

	public static TierWithParams New(TierDescription tier, bool isEnabled, int sectorSettlementsCount, int clanBattleBetMinAmount, float launderingDirtyCashPerPeriodModifier, bool canBuySettlement, ValueTuple<Int32, Int32> settlementOwnerTaxBonus, float settlementWithoutOwnerTax, float settlementWithOwnerTax, float settlementPurchaseTax, float sectorWithOwnerTax, InventoryItemsPriceDescription plotPrice, InventoryItemsPriceDescription buildingPriceForPlot, InventoryItemsPriceDescription settlementPrice, InventoryItemsPriceDescription buildingPriceForSettlement, InventoryItemsPriceDescription localMovePlotPrice) { }

}

