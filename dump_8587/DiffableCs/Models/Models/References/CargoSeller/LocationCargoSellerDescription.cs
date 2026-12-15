namespace Models.References.CargoSeller;

[BinarySerializable]
public class LocationCargoSellerDescription : Identified
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public CargoSellerDescription cargoSellerDescription; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal CargoSellerDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<CargoSellerDescription> <CargoSellerDescriptionFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x48

	public CargoSellerDescription CargoSellerDescription
	{
		 get { } //Length: 37
	}

	public Func<CargoSellerDescription> CargoSellerDescriptionFunc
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

	public LocationCargoSellerDescription(string id, int entityId, Func<CargoSellerDescription> cargoSellerDescriptionFunc, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

	public CargoSellerDescription get_CargoSellerDescription() { }

	[CompilerGenerated]
	public Func<CargoSellerDescription> get_CargoSellerDescriptionFunc() { }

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

	public static LocationCargoSellerDescription New(string id, int entityId, CargoSellerDescription cargoSellerDescription, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

}

