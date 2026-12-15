namespace DevToDev.Core.Internal.Restrictions;

internal class Validator : IValidator
{
	[CompilerGenerated]
	private Nullable<Int64> <NumberOfCurrencies>k__BackingField; //Field offset: 0x10

	public override Nullable<Int64> NumberOfCurrencies
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Validator() { }

	[CompilerGenerated]
	public override Nullable<Int64> get_NumberOfCurrencies() { }

	public override bool InInterval(string method, string argument, int value, int min, int max) { }

	public override bool InInterval(string method, string argument, long value, long min, long max) { }

	public override bool InInterval(string method, string argument, double value, double min, double max) { }

	public override bool NotEmpty(string method, string argument, string value) { }

	public override bool NotEmpty(string method, string argument, ICollection collection) { }

	public override bool NotNull(string method, string argument, TValue value) { }

	public override bool NotNullAndLengthIsEqual(string method, string argument, string value, long length) { }

	public override bool NotNullOrEmpty(string method, string argument, string value) { }

	public override bool NotNullOrEmpty(string method, string argument, ICollection collection) { }

	[CompilerGenerated]
	public override void set_NumberOfCurrencies(Nullable<Int64> value) { }

}

