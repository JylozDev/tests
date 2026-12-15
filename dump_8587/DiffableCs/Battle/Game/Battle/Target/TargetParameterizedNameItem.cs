namespace Game.Battle.Target;

public class TargetParameterizedNameItem : TargetName, IEquatable<TargetParameterizedNameItem>
{
	[CompilerGenerated]
	private readonly IVariable <FirstVariable>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IVariable <SecondVariable>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RarityItem <Rarity>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IVariable FirstVariable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RarityItem Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IVariable SecondVariable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TargetParameterizedNameItem(IVariable FirstVariable, IVariable SecondVariable, RarityItem Rarity = 0) { }

	[CompilerGenerated]
	protected TargetParameterizedNameItem(TargetParameterizedNameItem original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual TargetName <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IVariable FirstVariable, out IVariable SecondVariable, out RarityItem Rarity) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(TargetName other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TargetParameterizedNameItem other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public IVariable get_FirstVariable() { }

	[CompilerGenerated]
	public RarityItem get_Rarity() { }

	[CompilerGenerated]
	public IVariable get_SecondVariable() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TargetParameterizedNameItem left, TargetParameterizedNameItem right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TargetParameterizedNameItem left, TargetParameterizedNameItem right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_FirstVariable(IVariable value) { }

	[CompilerGenerated]
	public void set_Rarity(RarityItem value) { }

	[CompilerGenerated]
	public void set_SecondVariable(IVariable value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

