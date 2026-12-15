namespace Game.Battle.Target;

public class TargetLocalizedItem : TargetName, IEquatable<TargetLocalizedItem>
{
	[CompilerGenerated]
	private readonly LocalizedString <Item>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public LocalizedString Item
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TargetLocalizedItem(LocalizedString Item) { }

	[CompilerGenerated]
	protected TargetLocalizedItem(TargetLocalizedItem original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual TargetName <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out LocalizedString Item) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(TargetName other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TargetLocalizedItem other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public LocalizedString get_Item() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TargetLocalizedItem left, TargetLocalizedItem right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TargetLocalizedItem left, TargetLocalizedItem right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Item(LocalizedString value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

