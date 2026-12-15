namespace Framework.Core.Unit;

[IsReadOnly]
public struct Unit : IEquatable<Unit>
{

	public static Unit unit
	{
		 get { } //Length: 3
	}

	public override bool Equals(Unit other) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	public static Unit get_unit() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(Unit _, Unit __) { }

	public static bool op_Inequality(Unit _, Unit __) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

