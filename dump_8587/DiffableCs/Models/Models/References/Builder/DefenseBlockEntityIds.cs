namespace Models.References.Builder;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public class DefenseBlockEntityIds : IEquatable<DefenseBlockEntityIds>
{
	[CompilerGenerated]
	private readonly int <PublicModelEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <PrivateModelEntityId>k__BackingField; //Field offset: 0x14

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public int PrivateModelEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int PublicModelEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DefenseBlockEntityIds(int PublicModelEntityId, int PrivateModelEntityId) { }

	[CompilerGenerated]
	protected DefenseBlockEntityIds(DefenseBlockEntityIds original) { }

	[CompilerGenerated]
	public override DefenseBlockEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int PublicModelEntityId, out int PrivateModelEntityId) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(DefenseBlockEntityIds other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_PrivateModelEntityId() { }

	[CompilerGenerated]
	public int get_PublicModelEntityId() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(DefenseBlockEntityIds left, DefenseBlockEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(DefenseBlockEntityIds left, DefenseBlockEntityIds right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_PrivateModelEntityId(int value) { }

	[CompilerGenerated]
	public void set_PublicModelEntityId(int value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

