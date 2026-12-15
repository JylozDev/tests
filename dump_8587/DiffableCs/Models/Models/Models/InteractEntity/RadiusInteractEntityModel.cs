namespace Models.Models.InteractEntity;

public class RadiusInteractEntityModel : IInteractEntityModel, IEquatable<RadiusInteractEntityModel>
{
	[CompilerGenerated]
	private readonly IPositionModel <PositionModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <Bodies>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <InteractMaxDistance>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <InteractMaxSqrDistance>k__BackingField; //Field offset: 0x24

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

	public float InteractMaxDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float InteractMaxSqrDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public IPositionModel PositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RadiusInteractEntityModel(IPositionModel PositionModel, HashSet<PhysicsBodyId> Bodies, float InteractMaxDistance, float InteractMaxSqrDistance) { }

	[CompilerGenerated]
	protected RadiusInteractEntityModel(RadiusInteractEntityModel original) { }

	public RadiusInteractEntityModel(IPositionModel PositionModel, HashSet<PhysicsBodyId> Bodies, float InteractMaxDistance) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override RadiusInteractEntityModel <Clone>$() { }

	public override bool CheckInteractArea(Vector3 position) { }

	[CompilerGenerated]
	public void Deconstruct(out IPositionModel PositionModel, out HashSet<PhysicsBodyId>& Bodies, out float InteractMaxDistance, out float InteractMaxSqrDistance) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(RadiusInteractEntityModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public override HashSet<PhysicsBodyId> get_Bodies() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public float get_InteractMaxDistance() { }

	[CompilerGenerated]
	public float get_InteractMaxSqrDistance() { }

	[CompilerGenerated]
	public IPositionModel get_PositionModel() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	public override Vector3 GetPosition() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(RadiusInteractEntityModel left, RadiusInteractEntityModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(RadiusInteractEntityModel left, RadiusInteractEntityModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Bodies(HashSet<PhysicsBodyId> value) { }

	[CompilerGenerated]
	public void set_InteractMaxDistance(float value) { }

	[CompilerGenerated]
	public void set_InteractMaxSqrDistance(float value) { }

	[CompilerGenerated]
	public void set_PositionModel(IPositionModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

