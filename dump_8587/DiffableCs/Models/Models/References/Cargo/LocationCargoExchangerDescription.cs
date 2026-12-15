namespace Models.References.Cargo;

[BinarySerializable]
public class LocationCargoExchangerDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public CargoExchangerDescription cargoExchangerDescription; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal CargoExchangerDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CargoExchangerDescription> <CargoExchangerDescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x50

	public CargoExchangerDescription CargoExchangerDescription
	{
		 get { } //Length: 37
	}

	public Func<CargoExchangerDescription> CargoExchangerDescriptionFunc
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

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationCargoExchangerDescription(string id, int index, int entityId, Func<CargoExchangerDescription> cargoExchangerDescriptionFunc, Vector3 position, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription) { }

	public CargoExchangerDescription get_CargoExchangerDescription() { }

	[CompilerGenerated]
	public Func<CargoExchangerDescription> get_CargoExchangerDescriptionFunc() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public static LocationCargoExchangerDescription New(string id, int index, int entityId, CargoExchangerDescription cargoExchangerDescription, Vector3 position, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription) { }

}

