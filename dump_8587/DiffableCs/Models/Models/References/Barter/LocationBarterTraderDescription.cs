namespace Models.References.Barter;

[BinarySerializable]
public class LocationBarterTraderDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public BarterTraderDescription description; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal BarterTraderDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<BarterTraderDescription> <DescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x50

	public BarterTraderDescription Description
	{
		 get { } //Length: 37
	}

	public Func<BarterTraderDescription> DescriptionFunc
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

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationBarterTraderDescription(string id, int index, int entityId, Func<BarterTraderDescription> descriptionFunc, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies) { }

	public BarterTraderDescription get_Description() { }

	[CompilerGenerated]
	public Func<BarterTraderDescription> get_DescriptionFunc() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public static LocationBarterTraderDescription New(string id, int index, int entityId, BarterTraderDescription description, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies) { }

}

