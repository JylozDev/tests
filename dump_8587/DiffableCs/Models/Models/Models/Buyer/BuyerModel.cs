namespace Models.Models.Buyer;

public class BuyerModel
{
	private readonly BuyerData _data; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationBuyerDescription <Description>k__BackingField; //Field offset: 0x18

	public LocationBuyerDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuyerModel(BuyerData buyerData) { }

	[CompilerGenerated]
	public LocationBuyerDescription get_Description() { }

}

