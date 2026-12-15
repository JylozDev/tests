namespace Game.Battle.Target;

public class TargetLocalizedTagNameItem : TargetName, IEquatable<TargetLocalizedTagNameItem>
{
	[CompilerGenerated]
	private readonly BattleCharacterSlotModel <BattleCharacterSlotModel>k__BackingField; //Field offset: 0x10

	public BattleCharacterSlotModel BattleCharacterSlotModel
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

	public TargetLocalizedTagNameItem(BattleCharacterSlotModel BattleCharacterSlotModel) { }

	[CompilerGenerated]
	protected TargetLocalizedTagNameItem(TargetLocalizedTagNameItem original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual TargetName <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out BattleCharacterSlotModel BattleCharacterSlotModel) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(TargetName other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TargetLocalizedTagNameItem other) { }

	[CompilerGenerated]
	public BattleCharacterSlotModel get_BattleCharacterSlotModel() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TargetLocalizedTagNameItem left, TargetLocalizedTagNameItem right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TargetLocalizedTagNameItem left, TargetLocalizedTagNameItem right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_BattleCharacterSlotModel(BattleCharacterSlotModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

