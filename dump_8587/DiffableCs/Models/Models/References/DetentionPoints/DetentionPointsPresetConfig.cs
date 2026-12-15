namespace Models.References.DetentionPoints;

[Nullable(0)]
[NullableContext(1)]
public class DetentionPointsPresetConfig : IEquatable<DetentionPointsPresetConfig>
{
	[CompilerGenerated]
	private readonly int <MaxAmount>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public int MaxAmount
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DetentionPointsPresetConfig(int MaxAmount) { }

	[CompilerGenerated]
	protected DetentionPointsPresetConfig(DetentionPointsPresetConfig original) { }

	[CompilerGenerated]
	public override DetentionPointsPresetConfig <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int MaxAmount) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(DetentionPointsPresetConfig other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_MaxAmount() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(DetentionPointsPresetConfig left, DetentionPointsPresetConfig right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(DetentionPointsPresetConfig left, DetentionPointsPresetConfig right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_MaxAmount(int value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

