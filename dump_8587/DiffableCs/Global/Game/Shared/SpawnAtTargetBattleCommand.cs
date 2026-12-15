namespace Game.Shared;

public class SpawnAtTargetBattleCommand : ReviveCommand, IEquatable<SpawnAtTargetBattleCommand>
{
	[CompilerGenerated]
	private readonly UserTargetBattleDescription <Description>k__BackingField; //Field offset: 0x10

	public UserTargetBattleDescription Description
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

	public SpawnAtTargetBattleCommand(UserTargetBattleDescription Description) { }

	[CompilerGenerated]
	protected SpawnAtTargetBattleCommand(SpawnAtTargetBattleCommand original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ReviveCommand <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out UserTargetBattleDescription Description) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ReviveCommand other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SpawnAtTargetBattleCommand other) { }

	[CompilerGenerated]
	public UserTargetBattleDescription get_Description() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SpawnAtTargetBattleCommand left, SpawnAtTargetBattleCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SpawnAtTargetBattleCommand left, SpawnAtTargetBattleCommand right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Description(UserTargetBattleDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

