namespace Models.References.Door;

[BinarySerializable]
public class DoorPartDescription
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<DoorColliderDescription> <Colliders>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<DoorBreakableColliderDescription>> <BreakableCollidersCollection>k__BackingField; //Field offset: 0x28

	public IReadOnlyList<DoorBreakableColliderDescription> BreakableColliders
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<DoorBreakableColliderDescription>> BreakableCollidersCollection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<DoorColliderDescription> Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public DoorPartDescription(Vector3 position, IReadOnlyList<DoorColliderDescription> colliders, Lazy<IReadOnlyList`1<DoorBreakableColliderDescription>> breakableCollidersCollection) { }

	public IReadOnlyList<DoorBreakableColliderDescription> get_BreakableColliders() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<DoorBreakableColliderDescription>> get_BreakableCollidersCollection() { }

	[CompilerGenerated]
	public IReadOnlyList<DoorColliderDescription> get_Colliders() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

}

