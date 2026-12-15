namespace Models.References.PoliceBadgeRepository;

[BinarySerializable]
public class LocationPoliceBadgeRepositoryDescription
{
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x28

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationPoliceBadgeRepositoryDescription(Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies) { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

}

