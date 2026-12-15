namespace CommunityToolkit.HighPerformance;

[DebuggerDisplay("{ToString(),raw}")]
public sealed class Box
{

	private Box`1() { }

	[NullableContext(1)]
	public static Box<T> DangerousGetFrom(object obj) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[NullableContext(1)]
	public static Box<T> GetFrom(object obj) { }

	public virtual int GetHashCode() { }

	public static T op_Implicit(Box<T> box) { }

	public static Box<T> op_Implicit(T value) { }

	private static void ThrowInvalidCastExceptionForGetFrom() { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public static bool TryGetFrom(object obj, out Box<T>& box) { }

}

