namespace DevToDev.Core.Internal.Restrictions;

internal interface IValidator
{

	public Nullable<Int64> NumberOfCurrencies
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Int64> get_NumberOfCurrencies() { }

	public bool InInterval(string method, string argument, int value, int min, int max) { }

	public bool InInterval(string method, string argument, long value, long min, long max) { }

	public bool InInterval(string method, string argument, double value, double min, double max) { }

	public bool NotEmpty(string method, string argument, string value) { }

	public bool NotEmpty(string method, string argument, ICollection collection) { }

	public bool NotNull(string method, string argument, TValue value) { }

	public bool NotNullAndLengthIsEqual(string method, string argument, string value, long length) { }

	public bool NotNullOrEmpty(string method, string argument, string value) { }

	public bool NotNullOrEmpty(string method, string argument, ICollection collection) { }

	public void set_NumberOfCurrencies(Nullable<Int64> value) { }

}

