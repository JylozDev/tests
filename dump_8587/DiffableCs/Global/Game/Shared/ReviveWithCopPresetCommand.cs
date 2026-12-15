namespace Game.Shared;

public class ReviveWithCopPresetCommand : ReviveCommand, IEquatable<ReviveWithCopPresetCommand>
{
	[CompilerGenerated]
	private readonly CopPresetDescription <CopPreset>k__BackingField; //Field offset: 0x10

	public CopPresetDescription CopPreset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public ReviveWithCopPresetCommand(CopPresetDescription CopPreset) { }

	[CompilerGenerated]
	protected ReviveWithCopPresetCommand(ReviveWithCopPresetCommand original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ReviveCommand <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out CopPresetDescription CopPreset) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ReviveCommand other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ReviveWithCopPresetCommand other) { }

	[CompilerGenerated]
	public CopPresetDescription get_CopPreset() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ReviveWithCopPresetCommand left, ReviveWithCopPresetCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ReviveWithCopPresetCommand left, ReviveWithCopPresetCommand right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_CopPreset(CopPresetDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

