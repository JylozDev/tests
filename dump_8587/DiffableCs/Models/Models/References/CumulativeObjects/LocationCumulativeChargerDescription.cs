namespace Models.References.CumulativeObjects;

[BinarySerializable]
public class LocationCumulativeChargerDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public CumulativeChargerDescription description; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal CumulativeChargerDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CumulativeChargerDescription> <DescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x60

	public CumulativeChargerDescription CumulativeChargerDescription
	{
		 get { } //Length: 37
	}

	public Func<CumulativeChargerDescription> DescriptionFunc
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

	public LocationCumulativeChargerDescription(string id, int index, int entityId, Func<CumulativeChargerDescription> descriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

	public CumulativeChargerDescription get_CumulativeChargerDescription() { }

	[CompilerGenerated]
	public Func<CumulativeChargerDescription> get_DescriptionFunc() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public static LocationCumulativeChargerDescription New(string id, int index, int entityId, CumulativeChargerDescription description, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

}

