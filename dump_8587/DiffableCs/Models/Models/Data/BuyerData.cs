namespace Models.Data;

public class BuyerData : CompositeData
{
	[CompilerGenerated]
	private readonly LocationBuyerDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CashAmount>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Int32> CashAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationBuyerDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuyerData(LocationBuyerDescription locationBuyerDescription) { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CashAmount() { }

	[CompilerGenerated]
	public LocationBuyerDescription get_Description() { }

}

