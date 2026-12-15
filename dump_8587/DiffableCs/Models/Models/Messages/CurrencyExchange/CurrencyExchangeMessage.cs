namespace Models.Messages.CurrencyExchange;

public class CurrencyExchangeMessage : Message
{
	private readonly IPrimitiveData<Boolean> _isBuying; //Field offset: 0x20
	private readonly BattleEntityIdData _entityId; //Field offset: 0x28
	private readonly IPrimitiveData<Int32> _cryptoAmount; //Field offset: 0x30
	private readonly IPrimitiveData<Int32> _periodIndex; //Field offset: 0x38

	public int CryptoAmount
	{
		 get { } //Length: 70
	}

	public int EntityId
	{
		 get { } //Length: 60
	}

	public bool IsBuying
	{
		 get { } //Length: 70
	}

	public int PeriodIndex
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CurrencyExchangeMessage(bool isBuying, int entityId, int amount, int periodIndex) { }

	public CurrencyExchangeMessage() { }

	public int get_CryptoAmount() { }

	public int get_EntityId() { }

	public bool get_IsBuying() { }

	public int get_PeriodIndex() { }

	public virtual string get_Type() { }

}

