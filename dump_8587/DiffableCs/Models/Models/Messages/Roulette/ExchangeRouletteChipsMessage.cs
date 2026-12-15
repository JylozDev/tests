namespace Models.Messages.Roulette;

public class ExchangeRouletteChipsMessage : Message
{
	private readonly BattleEntityIdData _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<RouletteChipDescription> _chipDescription; //Field offset: 0x28
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x30
	private readonly IPrimitiveData<Boolean> _isSellingChips; //Field offset: 0x38

	public int Amount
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

	public bool IsSellingChips
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ExchangeRouletteChipsMessage(int entityId, RouletteChipDescription chipDescription, int amount, bool isSellingChips) { }

	public ExchangeRouletteChipsMessage() { }

	public int get_Amount() { }

	public RouletteChipDescription get_ChipDescription() { }

	public int get_EntityId() { }

	public bool get_IsSellingChips() { }

	public virtual string get_Type() { }

}

