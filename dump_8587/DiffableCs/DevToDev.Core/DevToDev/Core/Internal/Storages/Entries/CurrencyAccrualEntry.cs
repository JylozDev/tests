namespace DevToDev.Core.Internal.Storages.Entries;

internal class CurrencyAccrualEntry : DbModel
{

	public long Amount
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public string Name
	{
		 get { } //Length: 63
		 set { } //Length: 136
	}

	public string Source
	{
		 get { } //Length: 63
		 set { } //Length: 136
	}

	public EAccrualType Type
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public long UserId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public CurrencyAccrualEntry() { }

	public long get_Amount() { }

	public string get_Name() { }

	public string get_Source() { }

	public EAccrualType get_Type() { }

	public long get_UserId() { }

	public void set_Amount(long value) { }

	public void set_Name(string value) { }

	public void set_Source(string value) { }

	public void set_Type(EAccrualType value) { }

	public void set_UserId(long value) { }

}

