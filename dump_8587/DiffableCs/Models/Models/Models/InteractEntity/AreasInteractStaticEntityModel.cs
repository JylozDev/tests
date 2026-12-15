namespace Models.Models.InteractEntity;

public class AreasInteractStaticEntityModel : IInteractEntityModel, IEquatable<AreasInteractStaticEntityModel>
{
	[CompilerGenerated]
	private readonly IPositionModel <PositionModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <Bodies>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <InteractAreas>k__BackingField; //Field offset: 0x20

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

	public IReadOnlyList<OBB> InteractAreas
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

	public AreasInteractStaticEntityModel(IPositionModel PositionModel, HashSet<PhysicsBodyId> Bodies, IReadOnlyList<OBB> InteractAreas) { }

	[CompilerGenerated]
	protected AreasInteractStaticEntityModel(AreasInteractStaticEntityModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override AreasInteractStaticEntityModel <Clone>$() { }

	public override bool CheckInteractArea(Vector3 position) { }

	[CompilerGenerated]
	public void Deconstruct(out IPositionModel PositionModel, out HashSet<PhysicsBodyId>& Bodies, out IReadOnlyList<OBB>& InteractAreas) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(AreasInteractStaticEntityModel other) { }

	[CompilerGenerated]
	public override HashSet<PhysicsBodyId> get_Bodies() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_InteractAreas() { }

	[CompilerGenerated]
	public IPositionModel get_PositionModel() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	public override Vector3 GetPosition() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(AreasInteractStaticEntityModel left, AreasInteractStaticEntityModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(AreasInteractStaticEntityModel left, AreasInteractStaticEntityModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Bodies(HashSet<PhysicsBodyId> value) { }

	[CompilerGenerated]
	public void set_InteractAreas(IReadOnlyList<OBB> value) { }

	[CompilerGenerated]
	public void set_PositionModel(IPositionModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

