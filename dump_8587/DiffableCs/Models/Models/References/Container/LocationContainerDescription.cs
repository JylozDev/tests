namespace Models.References.Container;

[BinarySerializable]
public class LocationContainerDescription : EnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		public ContainerDescription containerDescription; //Field offset: 0x10
		public InventoryItemDescription requirementItem; //Field offset: 0x18
		public LocationSecurityAlarmDescription securityAlarmDescription; //Field offset: 0x20

		public <>c__DisplayClass43_0() { }

		internal ContainerDescription <New>b__0() { }

		internal InventoryItemDescription <New>b__1() { }

		internal LocationSecurityAlarmDescription <New>b__2() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <InventoryEntityId>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Func<ContainerDescription> <ContainerDescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <RequirementItemFunc>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Func<LocationSecurityAlarmDescription> <SecurityAlarmDescriptionFunc>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly bool <IsEventContainer>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly bool <IsCashWithdrawalContainer>k__BackingField; //Field offset: 0x79

	public ContainerDescription ContainerDescription
	{
		 get { } //Length: 37
	}

	public Func<ContainerDescription> ContainerDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public int InventoryEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsCashWithdrawalContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsEventContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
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

	public LocationContainerDescription(string id, int index, int entityId, int inventoryEntityId, Func<ContainerDescription> containerDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, Func<InventoryItemDescription> requirementItemFunc, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, bool isEventContainer, bool isCashWithdrawalContainer) { }

	public ContainerDescription get_ContainerDescription() { }

	[CompilerGenerated]
	public Func<ContainerDescription> get_ContainerDescriptionFunc() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public int get_InventoryEntityId() { }

	[CompilerGenerated]
	public bool get_IsCashWithdrawalContainer() { }

	[CompilerGenerated]
	public bool get_IsEventContainer() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public InventoryItemDescription get_RequirementItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_RequirementItemFunc() { }

	public LocationSecurityAlarmDescription get_SecurityAlarmDescription() { }

	[CompilerGenerated]
	public Func<LocationSecurityAlarmDescription> get_SecurityAlarmDescriptionFunc() { }

	public static LocationContainerDescription New(string id, int index, int entityId, int inventoryEntityId, ContainerDescription containerDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, InventoryItemDescription requirementItem, LocationSecurityAlarmDescription securityAlarmDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, bool isEventContainer, bool isCashWithdrawalContainer) { }

}

