namespace DevToDev.Analytics.Internal.Restrictions;

internal static class Validator
{
	[CompilerGenerated]
	private static Nullable<Int64> <NumberOfCurrencies>k__BackingField; //Field offset: 0x0

	public static Nullable<Int64> NumberOfCurrencies
	{
		[CompilerGenerated]
		 get { } //Length: 66
		[CompilerGenerated]
		 set { } //Length: 63
	}

	[CompilerGenerated]
	public static Nullable<Int64> get_NumberOfCurrencies() { }

	public static bool InInterval(string method, string argument, int value, int min, int max) { }

	public static bool InInterval(string method, string argument, long value, long min, long max) { }

	public static bool InInterval(string method, string argument, double value, double min, double max) { }

	public static bool NotContainsNullTerminator(string method, string argument, string value) { }

	public static bool NotEmpty(string method, string argument, string value) { }

	public static bool NotEmpty(string method, string argument, ICollection collection) { }

	public static bool NotNull(string method, string argument, TValue value) { }

	public static bool NotNullAndLengthIsEqual(string method, string argument, string value, long length) { }

	public static bool NotNullOrEmpty(string method, string argument, string value) { }

	public static bool NotNullOrEmpty(string method, string argument, ICollection collection) { }

	[CompilerGenerated]
	public static void set_NumberOfCurrencies(Nullable<Int64> value) { }

}

