namespace Game.Battle.Target;

public class TargetItemWithRarity : TargetName, IEquatable<TargetItemWithRarity>
{
	[CompilerGenerated]
	private readonly TargetName <Item>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly RarityItem <Rarity>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public TargetName Item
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

	public TargetItemWithRarity(TargetName Item, RarityItem Rarity) { }

	[CompilerGenerated]
	protected TargetItemWithRarity(TargetItemWithRarity original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual TargetName <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out TargetName Item, out RarityItem Rarity) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(TargetName other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TargetItemWithRarity other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public TargetName get_Item() { }

	[CompilerGenerated]
	public RarityItem get_Rarity() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TargetItemWithRarity left, TargetItemWithRarity right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TargetItemWithRarity left, TargetItemWithRarity right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Item(TargetName value) { }

	[CompilerGenerated]
	public void set_Rarity(RarityItem value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

