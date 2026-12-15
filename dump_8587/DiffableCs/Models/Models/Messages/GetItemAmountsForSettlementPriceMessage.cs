namespace Models.Messages;

public class GetItemAmountsForSettlementPriceMessage : Message
{
	private readonly IPrimitiveData<TierDescription> _tier; //Field offset: 0x20

	public TierDescription Tier
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GetItemAmountsForSettlementPriceMessage(TierDescription tier) { }

	public GetItemAmountsForSettlementPriceMessage() { }

	public TierDescription get_Tier() { }

	public virtual string get_Type() { }

}

