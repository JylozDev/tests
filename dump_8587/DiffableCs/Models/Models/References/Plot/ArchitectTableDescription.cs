namespace Models.References.Plot;

public class ArchitectTableDescription : IEquatable<ArchitectTableDescription>
{
	[CompilerGenerated]
	private readonly int <ModelEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly AABB <Aabb>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x68

	public AABB Aabb
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public int ModelEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public ArchitectTableDescription(int ModelEntityId, Vector3 Position, Quaternion Orientation, Vector3 InteractPoint, CollidersDescription Colliders, IReadOnlyList<OBB> Obbs, AABB Aabb, InteractDescription InteractDescription) { }

	[CompilerGenerated]
	protected ArchitectTableDescription(ArchitectTableDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override ArchitectTableDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out Vector3 Position, out Quaternion Orientation, out Vector3 InteractPoint, out CollidersDescription Colliders, out IReadOnlyList<OBB>& Obbs, out AABB Aabb, out InteractDescription InteractDescription) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ArchitectTableDescription other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public AABB get_Aabb() { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public int get_ModelEntityId() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ArchitectTableDescription left, ArchitectTableDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ArchitectTableDescription left, ArchitectTableDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Aabb(AABB value) { }

	[CompilerGenerated]
	public void set_Colliders(CollidersDescription value) { }

	[CompilerGenerated]
	public void set_InteractDescription(InteractDescription value) { }

	[CompilerGenerated]
	public void set_InteractPoint(Vector3 value) { }

	[CompilerGenerated]
	public void set_ModelEntityId(int value) { }

	[CompilerGenerated]
	public void set_Obbs(IReadOnlyList<OBB> value) { }

	[CompilerGenerated]
	public void set_Orientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

