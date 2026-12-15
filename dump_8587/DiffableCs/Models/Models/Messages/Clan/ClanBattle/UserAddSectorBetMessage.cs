namespace Models.Messages.Clan.ClanBattle;

public class UserAddSectorBetMessage : Message
{
	private readonly IPrimitiveData<SectorDescription> _sector; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x28

	public int Amount
	{
		 get { } //Length: 70
	}

	public SectorDescription Sector
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UserAddSectorBetMessage(SectorDescription sector, int amount) { }

	public UserAddSectorBetMessage() { }

	public int get_Amount() { }

	public SectorDescription get_Sector() { }

	public virtual string get_Type() { }

}

