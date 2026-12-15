namespace Models.Models.RegionUserBuySettlement;

public class RegionUserBuySettlementModel
{
	private readonly IPrimitiveData<SectorDescription> _sector; //Field offset: 0x10
	private readonly IPrimitiveData<SettlementDescription> _settlement; //Field offset: 0x18
	private readonly IPrimitiveData<String> _settlementName; //Field offset: 0x20

	public bool IsActive
	{
		 get { } //Length: 135
	}

	public SectorDescription Sector
	{
		 get { } //Length: 70
	}

	public SettlementDescription Settlement
	{
		 get { } //Length: 70
	}

	public string SettlementName
	{
		 get { } //Length: 70
	}

	public RegionUserBuySettlementModel(IPrimitiveData<SectorDescription> sector, IPrimitiveData<SettlementDescription> settlement, IPrimitiveData<String> settlementName) { }

	public bool get_IsActive() { }

	public SectorDescription get_Sector() { }

	public SettlementDescription get_Settlement() { }

	public string get_SettlementName() { }

	public void Set(SectorDescription sector, SettlementDescription settlement, string settlementName) { }

	public void Unset() { }

}

