namespace Models.Messages.Clan.ClanBattle;

public class UserJoinObjectClanBattleAppointmentMessage : Message
{
	private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _object; //Field offset: 0x20

	public ClanConquestObjectTypeDescription Object
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UserJoinObjectClanBattleAppointmentMessage(ClanConquestObjectTypeDescription object) { }

	public UserJoinObjectClanBattleAppointmentMessage() { }

	public ClanConquestObjectTypeDescription get_Object() { }

	public virtual string get_Type() { }

}

