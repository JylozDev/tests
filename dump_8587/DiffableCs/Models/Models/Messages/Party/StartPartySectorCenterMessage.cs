namespace Models.Messages.Party;

public class StartPartySectorCenterMessage : Message
{
	private readonly IPrimitiveData<SectorDescription> _sector; //Field offset: 0x20

	public SectorDescription Sector
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public StartPartySectorCenterMessage(SectorDescription sector) { }

	public StartPartySectorCenterMessage() { }

	public SectorDescription get_Sector() { }

	public virtual string get_Type() { }

}

