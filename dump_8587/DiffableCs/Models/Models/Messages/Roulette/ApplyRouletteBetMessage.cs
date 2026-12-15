namespace Models.Messages.Roulette;

public class ApplyRouletteBetMessage : Message
{
	private readonly BattleEntityIdData _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<RouletteBetDescription> _betDescription; //Field offset: 0x28
	private readonly IPrimitiveData<RouletteChipDescription> _chipDescription; //Field offset: 0x30

	public RouletteBetDescription BetDescription
	{
		 get { } //Length: 70
	}

	public RouletteChipDescription ChipDescription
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

	public ApplyRouletteBetMessage(int entityId, RouletteBetDescription betDescription, RouletteChipDescription chipDescription) { }

	public ApplyRouletteBetMessage() { }

	public RouletteBetDescription get_BetDescription() { }

	public RouletteChipDescription get_ChipDescription() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

