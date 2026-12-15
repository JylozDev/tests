namespace Models.References.Inventory;

[BinarySerializable]
public class BillOfSaleDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly BillOfSaleType <BillType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<TierDescription> <TierFunc>k__BackingField; //Field offset: 0x28

	public BillOfSaleType BillType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsPlotBillOfSale
	{
		 get { } //Length: 8
	}

	public bool IsSettlementBillOfSale
	{
		 get { } //Length: 8
	}

	public TierDescription Tier
	{
		 get { } //Length: 37
	}

	public Func<TierDescription> TierFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BillOfSaleDescription(string id, int index, BillOfSaleType billType, Func<TierDescription> tierFunc) { }

	[CompilerGenerated]
	public BillOfSaleType get_BillType() { }

	public bool get_IsPlotBillOfSale() { }

	public bool get_IsSettlementBillOfSale() { }

	public TierDescription get_Tier() { }

	[CompilerGenerated]
	public Func<TierDescription> get_TierFunc() { }

}

