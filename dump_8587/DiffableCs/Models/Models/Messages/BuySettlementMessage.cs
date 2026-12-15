namespace Models.Messages;

public class BuySettlementMessage : Message
{
	private readonly IPrimitiveData<SectorDescription> _sector; //Field offset: 0x20
	private readonly IPrimitiveData<SettlementDescription> _settlement; //Field offset: 0x28
	private readonly IPrimitiveData<String> _settlementName; //Field offset: 0x30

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

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BuySettlementMessage(SectorDescription sector, SettlementDescription settlement, string settlementName) { }

	public BuySettlementMessage() { }

	public SectorDescription get_Sector() { }

	public SettlementDescription get_Settlement() { }

	public string get_SettlementName() { }

	public virtual string get_Type() { }

}

