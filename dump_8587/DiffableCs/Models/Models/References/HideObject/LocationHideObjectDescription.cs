namespace Models.References.HideObject;

[BinarySerializable]
public class LocationHideObjectDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public HideObjectDescription hideObjectDescription; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal HideObjectDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<HideObjectDescription> <HideObjectDescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x60

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public HideObjectDescription HideObjectDescription
	{
		 get { } //Length: 37
	}

	public Func<HideObjectDescription> HideObjectDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public LocationHideObjectDescription(string id, int index, int entityId, Func<HideObjectDescription> hideObjectDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	public HideObjectDescription get_HideObjectDescription() { }

	[CompilerGenerated]
	public Func<HideObjectDescription> get_HideObjectDescriptionFunc() { }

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

	public static LocationHideObjectDescription New(string id, int index, int entityId, HideObjectDescription hideObjectDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription) { }

}

