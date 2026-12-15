namespace Models.Messages.Clan.ClanBattle;

public class CheatAddClanConquestSectorOwnerMessage : Message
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

	public CheatAddClanConquestSectorOwnerMessage(SectorDescription sector) { }

	public CheatAddClanConquestSectorOwnerMessage() { }

	public SectorDescription get_Sector() { }

	public virtual string get_Type() { }

}

