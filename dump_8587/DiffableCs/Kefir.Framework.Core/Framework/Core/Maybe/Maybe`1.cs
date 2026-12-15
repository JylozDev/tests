namespace Framework.Core.Maybe;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct Maybe : IEquatable<Maybe`1<T>>
{
	private readonly T _value; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <IsJust>k__BackingField; //Field offset: 0x0

	public T AsJust
	{
		 get { } //Length: 98
	}

	public bool IsJust
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsNothing
	{
		 get { } //Length: 40
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public static Maybe<T> Nothing
	{
		 get { } //Length: 10
	}

	private Maybe`1(T value) { }

	public override bool Equals(Maybe<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public T get_AsJust() { }

	[CompilerGenerated]
	public bool get_IsJust() { }

	public bool get_IsNothing() { }

	public static Maybe<T> get_Nothing() { }

	public virtual int GetHashCode() { }

	public static Maybe<T> Just(T value) { }

	public static bool op_Equality(Maybe<T> first, Maybe<T> second) { }

	public static bool op_Inequality(Maybe<T> first, Maybe<T> second) { }

	public virtual string ToString() { }

}

