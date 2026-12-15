namespace Models.Messages.Roulette;

public class RevokeRouletteBetMessage : Message
{
	private readonly BattleEntityIdData _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<RouletteBetDescription> _betDescription; //Field offset: 0x28

	public RouletteBetDescription BetDescription
	{
		 get { } //Length: 70
	}

	public int EntityId
	{
		 get { } //Length: 60
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public RevokeRouletteBetMessage(int entityId, RouletteBetDescription betDescription) { }

	public RevokeRouletteBetMessage() { }

	public RouletteBetDescription get_BetDescription() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

