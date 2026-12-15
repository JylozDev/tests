namespace Models.References.Cargo;

[BinarySerializable]
public class LocationEventCargoSpawnPointDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public CargoDescription cargoDescription; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal CargoDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private Vector3 <Rotation>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<CargoDescription> <CargoDescriptionFunc>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <InteractionPoint>k__BackingField; //Field offset: 0x50

	public CargoDescription CargoDescription
	{
		 get { } //Length: 37
	}

	public Func<CargoDescription> CargoDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 InteractionPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 Rotation
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public LocationEventCargoSpawnPointDescription(string id, int index, int entityId, Vector3 position, Vector3 rotation, Func<CargoDescription> cargoDescriptionFunc, Vector3 interactionPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

	public CargoDescription get_CargoDescription() { }

	[CompilerGenerated]
	public Func<CargoDescription> get_CargoDescriptionFunc() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractionPoint() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public Vector3 get_Rotation() { }

	public static LocationEventCargoSpawnPointDescription New(string id, int index, int entityId, Vector3 position, Vector3 rotation, CargoDescription cargoDescription, Vector3 interactionPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

	[CompilerGenerated]
	public void set_Rotation(Vector3 value) { }

}

