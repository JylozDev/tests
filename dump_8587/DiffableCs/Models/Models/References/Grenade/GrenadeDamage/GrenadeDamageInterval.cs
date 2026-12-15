namespace Models.References.Grenade.GrenadeDamage;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public class GrenadeDamageInterval : IEquatable<GrenadeDamageInterval>
{
	[CompilerGenerated]
	private readonly float <Length>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Damage>k__BackingField; //Field offset: 0x14

	public int Damage
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public float Length
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public GrenadeDamageInterval(float Length, int Damage) { }

	[CompilerGenerated]
	protected GrenadeDamageInterval(GrenadeDamageInterval original) { }

	[CompilerGenerated]
	public override GrenadeDamageInterval <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out float Length, out int Damage) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(GrenadeDamageInterval other) { }

	[CompilerGenerated]
	public int get_Damage() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public float get_Length() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(GrenadeDamageInterval left, GrenadeDamageInterval right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(GrenadeDamageInterval left, GrenadeDamageInterval right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Damage(int value) { }

	[CompilerGenerated]
	public void set_Length(float value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

