namespace Models.Models.UnlockEntity;

public class UnlockEntityModel : IEquatable<UnlockEntityModel>
{
	[CompilerGenerated]
	private readonly IPrimitiveModel<UnlockStateDescription> <UnlockState>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <UnlockTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InventoryItemDescription <RequirementItem>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InventoryItemDescription <LockpickItem>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly LocationSecurityAlarmDescription <SecurityAlarmDescription>k__BackingField; //Field offset: 0x30

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public InventoryItemDescription LockpickItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public InventoryItemDescription RequirementItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocationSecurityAlarmDescription SecurityAlarmDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IPrimitiveModel<UnlockStateDescription> UnlockState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public long UnlockTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public UnlockEntityModel(IPrimitiveModel<UnlockStateDescription> UnlockState, long UnlockTime, InventoryItemDescription RequirementItem, InventoryItemDescription LockpickItem, LocationSecurityAlarmDescription SecurityAlarmDescription) { }

	[CompilerGenerated]
	protected UnlockEntityModel(UnlockEntityModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override UnlockEntityModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IPrimitiveModel<UnlockStateDescription>& UnlockState, out long UnlockTime, out InventoryItemDescription RequirementItem, out InventoryItemDescription LockpickItem, out LocationSecurityAlarmDescription SecurityAlarmDescription) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(UnlockEntityModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public InventoryItemDescription get_LockpickItem() { }

	[CompilerGenerated]
	public InventoryItemDescription get_RequirementItem() { }

	[CompilerGenerated]
	public LocationSecurityAlarmDescription get_SecurityAlarmDescription() { }

	[CompilerGenerated]
	public IPrimitiveModel<UnlockStateDescription> get_UnlockState() { }

	[CompilerGenerated]
	public long get_UnlockTime() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(UnlockEntityModel left, UnlockEntityModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(UnlockEntityModel left, UnlockEntityModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_LockpickItem(InventoryItemDescription value) { }

	[CompilerGenerated]
	public void set_RequirementItem(InventoryItemDescription value) { }

	[CompilerGenerated]
	public void set_SecurityAlarmDescription(LocationSecurityAlarmDescription value) { }

	[CompilerGenerated]
	public void set_UnlockState(IPrimitiveModel<UnlockStateDescription> value) { }

	[CompilerGenerated]
	public void set_UnlockTime(long value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

