namespace Game.Global;

public class SettlementOwnersModel
{
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x10

	public bool CanBuySettlement
	{
		 get { } //Length: 103
	}

	public ValueCollection<Int32, OwnedSettlementData> PlayerOwnedSettlements
	{
		 get { } //Length: 29
	}

	public int PlayerOwnedSettlementsAmount
	{
		 get { } //Length: 29
	}

	public SettlementOwnersModel(RegionUserModel regionUserModel) { }

	public bool ContainsPlayerOwnedSettlements(ValueTuple<SectorDescription, SettlementDescription> item) { }

	public bool get_CanBuySettlement() { }

	public ValueCollection<Int32, OwnedSettlementData> get_PlayerOwnedSettlements() { }

	public int get_PlayerOwnedSettlementsAmount() { }

}

