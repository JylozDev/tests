namespace Models.Messages.Party;

public class StartPartySettlementMessage : Message
{
	private readonly IPrimitiveData<SectorDescription> _sector; //Field offset: 0x20
	private readonly IPrimitiveData<SettlementDescription> _settlement; //Field offset: 0x28

	public SectorDescription Sector
	{
		 get { } //Length: 70
	}

	public SettlementDescription Settlement
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public StartPartySettlementMessage(SectorDescription sector, SettlementDescription settlement) { }

	public StartPartySettlementMessage() { }

	public SectorDescription get_Sector() { }

	public SettlementDescription get_Settlement() { }

	public virtual string get_Type() { }

}

