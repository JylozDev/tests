namespace Models.References.Location.LocationTraders;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public class LocationNpcDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		[Nullable(0)]
		public NPCDescription npcDescription; //Field offset: 0x10
		[Nullable(0)]
		public TraderInventoryDescription traderInventory; //Field offset: 0x18

		public <>c__DisplayClass32_0() { }

		internal NPCDescription <New>b__0() { }

		internal TraderInventoryDescription <New>b__1() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<NPCDescription> <NpcDescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly Func<TraderInventoryDescription> <TraderInventoryFunc>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Nullable(2)]
	private readonly LocationVigilantNpcDescription <VigilantNpcDescription>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x78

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

	public NPCDescription NpcDescription
	{
		 get { } //Length: 37
	}

	public Func<NPCDescription> NpcDescriptionFunc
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

	[Nullable(2)]
	public TraderInventoryDescription TraderInventory
	{
		[NullableContext(2)]
		 get { } //Length: 37
	}

	public Func<TraderInventoryDescription> TraderInventoryFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(2)]
	public LocationVigilantNpcDescription VigilantNpcDescription
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public LocationNpcDescription(string id, int index, int entityId, Func<NPCDescription> npcDescriptionFunc, Vector3 position, Quaternion orientation, Func<TraderInventoryDescription> traderInventoryFunc, LocationVigilantNpcDescription vigilantNpcDescription, InteractDescription interactDescription, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	public NPCDescription get_NpcDescription() { }

	[CompilerGenerated]
	public Func<NPCDescription> get_NpcDescriptionFunc() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[NullableContext(2)]
	public TraderInventoryDescription get_TraderInventory() { }

	[CompilerGenerated]
	public Func<TraderInventoryDescription> get_TraderInventoryFunc() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public LocationVigilantNpcDescription get_VigilantNpcDescription() { }

	public static LocationNpcDescription New(string id, int index, int entityId, NPCDescription npcDescription, Vector3 position, Quaternion orientation, TraderInventoryDescription traderInventory, LocationVigilantNpcDescription vigilantNpcDescription, InteractDescription interactDescription, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

}

