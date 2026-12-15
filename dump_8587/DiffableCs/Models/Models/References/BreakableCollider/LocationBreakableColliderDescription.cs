namespace Models.References.BreakableCollider;

[BinarySerializable]
public class LocationBreakableColliderDescription : EnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public BreakableColliderDescription breakableColliderDescription; //Field offset: 0x10

		public <>c__DisplayClass33_0() { }

		internal BreakableColliderDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<BreakableColliderDescription> <BreakableColliderDescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly Vector3 <Size>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly bool <IsBreakableByRequest>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly int <WindowIndex>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x78

	public BreakableColliderDescription BreakableColliderDescription
	{
		 get { } //Length: 37
	}

	public Func<BreakableColliderDescription> BreakableColliderDescriptionFunc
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

	public bool IsBreakableByRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public Vector3 Size
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public int WindowIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public LocationBreakableColliderDescription(string id, int index, int entityId, Func<BreakableColliderDescription> breakableColliderDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 size, bool isBreakableByRequest, int windowIndex, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

	public BreakableColliderDescription get_BreakableColliderDescription() { }

	[CompilerGenerated]
	public Func<BreakableColliderDescription> get_BreakableColliderDescriptionFunc() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public bool get_IsBreakableByRequest() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public Vector3 get_Size() { }

	[CompilerGenerated]
	public int get_WindowIndex() { }

	public static LocationBreakableColliderDescription New(string id, int index, int entityId, BreakableColliderDescription breakableColliderDescription, Vector3 position, Quaternion orientation, Vector3 size, bool isBreakableByRequest, int windowIndex, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

}

