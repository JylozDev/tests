namespace Models.ReferencesProject.Descriptions.Inventory;

public static class BillOfSaleDescriptions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TierDescription <.cctor>b__8_0() { }

		internal TierDescription <.cctor>b__8_1() { }

		internal TierDescription <.cctor>b__8_2() { }

		internal TierDescription <.cctor>b__8_3() { }

	}

	private static readonly Enum<BillOfSaleDescription> _enum; //Field offset: 0x0
	public static readonly BillOfSaleDescription PlotBillOfSaleTier1; //Field offset: 0x8
	public static readonly BillOfSaleDescription PlotBillOfSaleTier2; //Field offset: 0x10
	public static readonly BillOfSaleDescription PlotBillOfSaleTier3; //Field offset: 0x18
	public static readonly BillOfSaleDescription SettlementBillOfSale; //Field offset: 0x20

	public static ReadOnlyEnum<BillOfSaleDescription> Enum
	{
		 get { } //Length: 78
	}

	private static BillOfSaleDescriptions() { }

	public static ReadOnlyEnum<BillOfSaleDescription> get_Enum() { }

	private static BillOfSaleDescription New(string id, BillOfSaleType type, Func<TierDescription> tierFunc) { }

}

