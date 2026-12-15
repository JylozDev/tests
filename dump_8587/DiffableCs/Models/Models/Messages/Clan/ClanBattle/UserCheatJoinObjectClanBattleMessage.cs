namespace Models.Messages.Clan.ClanBattle;

public class UserCheatJoinObjectClanBattleMessage : Message
{
	private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _objectType; //Field offset: 0x20
	private readonly IPrimitiveData<ClanBattleTeamDescription> _team; //Field offset: 0x28

	public ClanConquestObjectTypeDescription ObjectType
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

	public UserCheatJoinObjectClanBattleMessage(ClanConquestObjectTypeDescription objectType, ClanBattleTeamDescription team) { }

	public UserCheatJoinObjectClanBattleMessage() { }

	public ClanConquestObjectTypeDescription get_ObjectType() { }

	public ClanBattleTeamDescription get_Team() { }

	public virtual string get_Type() { }

}

