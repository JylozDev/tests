namespace Models.Models.Realm;

[BinarySerializable]
[IsReadOnly]
public struct RealmVersion : IComparable<RealmVersion>, IEquatable<RealmVersion>
{
	public const int EmptyRaw = -1; //Field offset: 0x0
	public const int MinRaw = -1; //Field offset: 0x0
	public const int MaxRaw = 2147483647; //Field offset: 0x0
	public static readonly RealmVersion Empty; //Field offset: 0x0
	public static readonly RealmVersion Min; //Field offset: 0x4
	public static readonly RealmVersion Max; //Field offset: 0x8
	[CompilerGenerated]
	private readonly int <Value>k__BackingField; //Field offset: 0x0

	public int Value
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	private static RealmVersion() { }

	public RealmVersion(int value) { }

	public override int CompareTo(RealmVersion other) { }

	public override bool Equals(RealmVersion other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public int get_Value() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(RealmVersion left, RealmVersion right) { }

	public static bool op_GreaterThan(RealmVersion left, RealmVersion right) { }

	public static bool op_GreaterThanOrEqual(RealmVersion left, RealmVersion right) { }

	public static bool op_Inequality(RealmVersion left, RealmVersion right) { }

	public static bool op_LessThan(RealmVersion left, RealmVersion right) { }

	public static bool op_LessThanOrEqual(RealmVersion left, RealmVersion right) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

