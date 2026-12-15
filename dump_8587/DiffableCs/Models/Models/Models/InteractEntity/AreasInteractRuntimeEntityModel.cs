namespace Models.Models.InteractEntity;

public class AreasInteractRuntimeEntityModel : IInteractEntityModel, IEquatable<AreasInteractRuntimeEntityModel>
{
	[CompilerGenerated]
	private readonly IPositionModel <PositionModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ITransformModel <Transform>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <Bodies>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <LocalInteractAreas>k__BackingField; //Field offset: 0x28

	public override HashSet<PhysicsBodyId> Bodies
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

	public IReadOnlyList<OBB> LocalInteractAreas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IPositionModel PositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ITransformModel Transform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AreasInteractRuntimeEntityModel(IPositionModel PositionModel, ITransformModel Transform, HashSet<PhysicsBodyId> Bodies, IReadOnlyList<OBB> LocalInteractAreas) { }

	[CompilerGenerated]
	protected AreasInteractRuntimeEntityModel(AreasInteractRuntimeEntityModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override AreasInteractRuntimeEntityModel <Clone>$() { }

	public override bool CheckInteractArea(Vector3 position) { }

	[CompilerGenerated]
	public void Deconstruct(out IPositionModel PositionModel, out ITransformModel Transform, out HashSet<PhysicsBodyId>& Bodies, out IReadOnlyList<OBB>& LocalInteractAreas) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(AreasInteractRuntimeEntityModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public override HashSet<PhysicsBodyId> get_Bodies() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_LocalInteractAreas() { }

	[CompilerGenerated]
	public IPositionModel get_PositionModel() { }

	[CompilerGenerated]
	public ITransformModel get_Transform() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	public override Vector3 GetPosition() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(AreasInteractRuntimeEntityModel left, AreasInteractRuntimeEntityModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(AreasInteractRuntimeEntityModel left, AreasInteractRuntimeEntityModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Bodies(HashSet<PhysicsBodyId> value) { }

	[CompilerGenerated]
	public void set_LocalInteractAreas(IReadOnlyList<OBB> value) { }

	[CompilerGenerated]
	public void set_PositionModel(IPositionModel value) { }

	[CompilerGenerated]
	public void set_Transform(ITransformModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

