namespace Models.References.Access;

[BinarySerializable]
public class LocationAccessEntityDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public AccessEntityDescription description; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal AccessEntityDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<AccessEntityDescription> <DescriptionFunc>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <AccessGrantedIgnoreStaticBodies>k__BackingField; //Field offset: 0x58

	public HashSet<PhysicsBodyId> AccessGrantedIgnoreStaticBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AccessEntityDescription Description
	{
		 get { } //Length: 37
	}

	public Func<AccessEntityDescription> DescriptionFunc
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

	public LocationAccessEntityDescription(string id, int index, int entityId, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, Func<AccessEntityDescription> descriptionFunc, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, HashSet<PhysicsBodyId> accessGrantedIgnoreStaticBodies) { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_AccessGrantedIgnoreStaticBodies() { }

	public AccessEntityDescription get_Description() { }

	[CompilerGenerated]
	public Func<AccessEntityDescription> get_DescriptionFunc() { }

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

	public static LocationAccessEntityDescription New(string id, int index, int entityId, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, AccessEntityDescription description, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, HashSet<PhysicsBodyId> accessGrantedIgnoreStaticBodies) { }

}

