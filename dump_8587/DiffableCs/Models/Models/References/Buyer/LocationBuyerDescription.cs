namespace Models.References.Buyer;

[BinarySerializable]
public class LocationBuyerDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <CashLootNodeEntityId>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <InventoryEntityId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x50

	public int CashLootNodeEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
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

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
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

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationBuyerDescription(string id, int index, int entityId, int inventoryEntityId, int cashLootNodeEntityId, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies) { }

	[CompilerGenerated]
	public int get_CashLootNodeEntityId() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public int get_InventoryEntityId() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

}

