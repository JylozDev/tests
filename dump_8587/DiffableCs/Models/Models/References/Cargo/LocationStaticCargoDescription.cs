namespace Models.References.Cargo;

[BinarySerializable]
public class LocationStaticCargoDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public CargoDescription cargoDescription; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal CargoDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Func<CargoDescription> <CargoDescriptionFunc>k__BackingField; //Field offset: 0x30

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

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationStaticCargoDescription(string id, int index, int entityId, Vector3 position, Func<CargoDescription> cargoDescriptionFunc) { }

	public CargoDescription get_CargoDescription() { }

	[CompilerGenerated]
	public Func<CargoDescription> get_CargoDescriptionFunc() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public static LocationStaticCargoDescription New(string id, int index, int entityId, Vector3 position, CargoDescription cargoDescription) { }

}

