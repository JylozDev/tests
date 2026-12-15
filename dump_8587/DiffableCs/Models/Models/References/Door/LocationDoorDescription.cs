namespace Models.References.Door;

[BinarySerializable]
public class LocationDoorDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public DoorDescription doorDescription; //Field offset: 0x10
		public UnlockStateDescription unlockState; //Field offset: 0x18
		public InventoryItemDescription requirementItem; //Field offset: 0x20
		public LocationSecurityAlarmDescription securityAlarmDescription; //Field offset: 0x28
		public GrandHeistDescription grandHeistDescription; //Field offset: 0x30
		public AchievementDescription unlockAchievementDescription; //Field offset: 0x38

		public <>c__DisplayClass50_0() { }

		internal DoorDescription <New>b__0() { }

		internal UnlockStateDescription <New>b__1() { }

		internal InventoryItemDescription <New>b__2() { }

		internal LocationSecurityAlarmDescription <New>b__3() { }

		internal GrandHeistDescription <New>b__4() { }

		internal AchievementDescription <New>b__5() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<DoorDescription> <DoorDescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <WorldPosition>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Quaternion <WorldOrientation>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Func<UnlockStateDescription> <UnlockStateFunc>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <RequirementItemFunc>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Func<LocationSecurityAlarmDescription> <SecurityAlarmDescriptionFunc>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Func<GrandHeistDescription> <GrandHeistDescriptionFunc>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly Func<AchievementDescription> <UnlockAchievementDescriptionFunc>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly DoorOpenDirection <OpenDirection>k__BackingField; //Field offset: 0x88

	public DoorDescription DoorDescription
	{
		 get { } //Length: 37
	}

	public Func<DoorDescription> DoorDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public GrandHeistDescription GrandHeistDescription
	{
		 get { } //Length: 37
	}

	public Func<GrandHeistDescription> GrandHeistDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public DoorOpenDirection OpenDirection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryItemDescription RequirementItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> RequirementItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationSecurityAlarmDescription SecurityAlarmDescription
	{
		 get { } //Length: 37
	}

	public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AchievementDescription UnlockAchievementDescription
	{
		 get { } //Length: 40
	}

	public Func<AchievementDescription> UnlockAchievementDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnlockStateDescription UnlockState
	{
		 get { } //Length: 37
	}

	public Func<UnlockStateDescription> UnlockStateFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Quaternion WorldOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Vector3 WorldPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationDoorDescription(string id, int index, int entityId, Func<DoorDescription> doorDescriptionFunc, Vector3 worldPosition, Quaternion worldOrientation, Func<UnlockStateDescription> unlockStateFunc, Func<InventoryItemDescription> requirementItemFunc, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, Func<GrandHeistDescription> grandHeistDescriptionFunc, Func<AchievementDescription> unlockAchievementDescriptionFunc, DoorOpenDirection openDirection) { }

	public DoorDescription get_DoorDescription() { }

	[CompilerGenerated]
	public Func<DoorDescription> get_DoorDescriptionFunc() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	public GrandHeistDescription get_GrandHeistDescription() { }

	[CompilerGenerated]
	public Func<GrandHeistDescription> get_GrandHeistDescriptionFunc() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public DoorOpenDirection get_OpenDirection() { }

	public InventoryItemDescription get_RequirementItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_RequirementItemFunc() { }

	public LocationSecurityAlarmDescription get_SecurityAlarmDescription() { }

	[CompilerGenerated]
	public Func<LocationSecurityAlarmDescription> get_SecurityAlarmDescriptionFunc() { }

	public AchievementDescription get_UnlockAchievementDescription() { }

	[CompilerGenerated]
	public Func<AchievementDescription> get_UnlockAchievementDescriptionFunc() { }

	public UnlockStateDescription get_UnlockState() { }

	[CompilerGenerated]
	public Func<UnlockStateDescription> get_UnlockStateFunc() { }

	[CompilerGenerated]
	public Quaternion get_WorldOrientation() { }

	[CompilerGenerated]
	public Vector3 get_WorldPosition() { }

	public int GetBreakableColliderEntityId(int index) { }

	public static LocationDoorDescription New(string id, int index, int entityId, DoorDescription doorDescription, Vector3 worldPosition, Quaternion worldOrientation, UnlockStateDescription unlockState, InventoryItemDescription requirementItem, LocationSecurityAlarmDescription securityAlarmDescription, GrandHeistDescription grandHeistDescription, AchievementDescription unlockAchievementDescription, DoorOpenDirection openDirection) { }

}

