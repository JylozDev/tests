namespace Models.Messages.Clan.ClanBattle;

public class BattleAddObjectBetMessage : Message
{
	private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _objectType; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x28

	public int Amount
	{
		 get { } //Length: 70
	}

	public ClanConquestObjectTypeDescription ObjectType
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BattleAddObjectBetMessage(ClanConquestObjectTypeDescription objectType, int amount) { }

	public BattleAddObjectBetMessage() { }

	public int get_Amount() { }

	public ClanConquestObjectTypeDescription get_ObjectType() { }

	public virtual string get_Type() { }

}

