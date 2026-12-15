namespace Game.Shared;

public class SpawnByMainBuildingCommand : ReviveCommand, IEquatable<SpawnByMainBuildingCommand>
{
	[CompilerGenerated]
	private readonly FirstAidCabinetSlotDescription <FirstAidCabinetSlot>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public FirstAidCabinetSlotDescription FirstAidCabinetSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SpawnByMainBuildingCommand(FirstAidCabinetSlotDescription FirstAidCabinetSlot) { }

	[CompilerGenerated]
	protected SpawnByMainBuildingCommand(SpawnByMainBuildingCommand original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ReviveCommand <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out FirstAidCabinetSlotDescription FirstAidCabinetSlot) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ReviveCommand other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SpawnByMainBuildingCommand other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public FirstAidCabinetSlotDescription get_FirstAidCabinetSlot() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SpawnByMainBuildingCommand left, SpawnByMainBuildingCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SpawnByMainBuildingCommand left, SpawnByMainBuildingCommand right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_FirstAidCabinetSlot(FirstAidCabinetSlotDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

