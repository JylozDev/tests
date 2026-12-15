namespace Models.Messages.CurrencyExchange;

public class CheatCurrencyExchangeFutureRatesMessage : Message
{
	private readonly IPrimitiveData<Int32> _periodIndex; //Field offset: 0x20

	public int PeriodIndex
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatCurrencyExchangeFutureRatesMessage(int periodIndex) { }

	public CheatCurrencyExchangeFutureRatesMessage() { }

	public int get_PeriodIndex() { }

	public virtual string get_Type() { }

}

