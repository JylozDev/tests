namespace Models.References.Cargo;

[BinarySerializable]
public class LocationRandomCargoDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Quaternion <Rotation>k__BackingField; //Field offset: 0x30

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

	public Quaternion Rotation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public LocationRandomCargoDescription(string id, int index, int entityId, Vector3 position, Quaternion rotation) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public Quaternion get_Rotation() { }

	public static LocationRandomCargoDescription New(string id, int index, int entityId, Vector3 position, Quaternion rotation) { }

}

