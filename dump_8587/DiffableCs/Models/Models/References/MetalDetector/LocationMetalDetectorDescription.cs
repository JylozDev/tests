namespace Models.References.MetalDetector;

[BinarySerializable]
public class LocationMetalDetectorDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public MetalDetectorDescription description; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal MetalDetectorDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<MetalDetectorDescription> <DescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Quaternion <Rotation>k__BackingField; //Field offset: 0x3C

	public MetalDetectorDescription Description
	{
		 get { } //Length: 37
	}

	public Func<MetalDetectorDescription> DescriptionFunc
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

	public Quaternion Rotation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public LocationMetalDetectorDescription(string id, int index, int entityId, Func<MetalDetectorDescription> descriptionFunc, Vector3 position, Quaternion rotation) { }

	public MetalDetectorDescription get_Description() { }

	[CompilerGenerated]
	public Func<MetalDetectorDescription> get_DescriptionFunc() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public Quaternion get_Rotation() { }

	public static LocationMetalDetectorDescription New(string id, int index, int entityId, MetalDetectorDescription description, Vector3 position, Quaternion rotation) { }

}

