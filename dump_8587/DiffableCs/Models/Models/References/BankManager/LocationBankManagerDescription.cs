namespace Models.References.BankManager;

[BinarySerializable]
public class LocationBankManagerDescription
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <NpcEntityId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x30

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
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

	public int NpcEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public LocationBankManagerDescription(int entityId, int npcEntityId, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public int get_NpcEntityId() { }

}

