namespace Models.Messages.Clan.ClanBattle;

public class UserCheatJoinSectorClanBattleMessage : Message
{
	private readonly IPrimitiveData<SectorDescription> _sector; //Field offset: 0x20
	private readonly IPrimitiveData<ClanBattleTeamDescription> _team; //Field offset: 0x28

	public SectorDescription Sector
	{
		 get { } //Length: 70
	}

	public ClanBattleTeamDescription Team
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UserCheatJoinSectorClanBattleMessage(SectorDescription sector, ClanBattleTeamDescription team) { }

	public UserCheatJoinSectorClanBattleMessage() { }

	public SectorDescription get_Sector() { }

	public ClanBattleTeamDescription get_Team() { }

	public virtual string get_Type() { }

}

