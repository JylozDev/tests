namespace Game.Battle.Taxes.Settlement;

public class TaxCollectionSettlementModel
{
	public bool HasSettlementOwner; //Field offset: 0x10
	public bool IsPlayerOwner; //Field offset: 0x11
	public bool HasActiveTaxes; //Field offset: 0x12
	public long TimeToActiveTaxes; //Field offset: 0x18
	public long TaxCooldownEndTs; //Field offset: 0x20
	public string OwnerNickname; //Field offset: 0x28

	public bool CanPlayerStartCollection
	{
		 get { } //Length: 14
	}

	public bool CanTakeTax
	{
		 get { } //Length: 20
	}

	public TaxCollectionSettlementModel() { }

	public bool get_CanPlayerStartCollection() { }

	public bool get_CanTakeTax() { }

}

