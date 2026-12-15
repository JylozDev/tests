namespace Models.Messages.Clan.ClanBattle;

public class UserChangeSectorStartOffsetIndexMessage : Message
{
	private readonly IPrimitiveData<SectorDescription> _sector; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _startOffsetIndex; //Field offset: 0x28

	public SectorDescription Sector
	{
		 get { } //Length: 70
	}

	public int StartOffsetIndex
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UserChangeSectorStartOffsetIndexMessage(SectorDescription sector, int startOffsetIndex) { }

	public UserChangeSectorStartOffsetIndexMessage() { }

	public SectorDescription get_Sector() { }

	public int get_StartOffsetIndex() { }

	public virtual string get_Type() { }

}

