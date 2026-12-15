namespace Game.Shared;

public class SpawnByOutBuildingCommand : ReviveCommand, IEquatable<SpawnByOutBuildingCommand>
{
	[CompilerGenerated]
	private readonly OutbuildingSlotDescription <OutbuildingSlot>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly FirstAidCabinetSlotDescription <FirstAidCabinetSlot>k__BackingField; //Field offset: 0x18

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

	public OutbuildingSlotDescription OutbuildingSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SpawnByOutBuildingCommand(OutbuildingSlotDescription OutbuildingSlot, FirstAidCabinetSlotDescription FirstAidCabinetSlot) { }

	[CompilerGenerated]
	protected SpawnByOutBuildingCommand(SpawnByOutBuildingCommand original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ReviveCommand <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out FirstAidCabinetSlotDescription FirstAidCabinetSlot) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ReviveCommand other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SpawnByOutBuildingCommand other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public FirstAidCabinetSlotDescription get_FirstAidCabinetSlot() { }

	[CompilerGenerated]
	public OutbuildingSlotDescription get_OutbuildingSlot() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SpawnByOutBuildingCommand left, SpawnByOutBuildingCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SpawnByOutBuildingCommand left, SpawnByOutBuildingCommand right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_FirstAidCabinetSlot(FirstAidCabinetSlotDescription value) { }

	[CompilerGenerated]
	public void set_OutbuildingSlot(OutbuildingSlotDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

