namespace Sentry.Internal;

internal struct InterlockedBoolean
{
	private const int True = 1; //Field offset: 0x0
	private const int False = 0; //Field offset: 0x0
	private int _value; //Field offset: 0x0

	[Browsable(False)]
	internal int ValueForTests
	{
		internal get { } //Length: 21
	}

	public InterlockedBoolean() { }

	public InterlockedBoolean(bool value) { }

	public bool CompareExchange(bool value, bool comparand) { }

	public bool Exchange(bool newValue) { }

	internal int get_ValueForTests() { }

	public static bool op_Implicit(InterlockedBoolean this) { }

	public static InterlockedBoolean op_Implicit(bool this) { }

}

