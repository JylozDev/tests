namespace Game.Battle.Taxes.Clan;

public class TaxCollectionClanModel
{
	public bool HasClan; //Field offset: 0x10
	public bool IsPlayerLeader; //Field offset: 0x11
	public bool IsInClanSettlement; //Field offset: 0x12
	public bool HasConquests; //Field offset: 0x13
	public bool HasActiveTaxes; //Field offset: 0x14
	public long TaxCooldownEndTs; //Field offset: 0x18
	public long TimeToActiveTaxes; //Field offset: 0x20

	public bool CanPlayerSeeTimer
	{
		 get { } //Length: 20
	}

	public bool CanPlayerStartCollection
	{
		 get { } //Length: 26
	}

	public bool CanTakeTax
	{
		 get { } //Length: 32
	}

	public TaxCollectionClanModel() { }

	public bool get_CanPlayerSeeTimer() { }

	public bool get_CanPlayerStartCollection() { }

	public bool get_CanTakeTax() { }

}

