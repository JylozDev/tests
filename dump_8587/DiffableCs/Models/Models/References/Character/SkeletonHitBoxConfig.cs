namespace Models.References.Character;

[BinarySerializable]
public class SkeletonHitBoxConfig
{
	[CompilerGenerated]
	private readonly SkeletonHitBoxSphereDescription[] <Spheres>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SkeletonHitBoxCapsuleDescription[] <Capsules>k__BackingField; //Field offset: 0x18

	public SkeletonHitBoxCapsuleDescription[] Capsules
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CapsulesCount
	{
		 get { } //Length: 26
	}

	public SkeletonHitBoxSphereDescription[] Spheres
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SpheresCount
	{
		 get { } //Length: 26
	}

	public SkeletonHitBoxConfig(SkeletonHitBoxSphereDescription[] spheres, SkeletonHitBoxCapsuleDescription[] capsules) { }

	[CompilerGenerated]
	public SkeletonHitBoxCapsuleDescription[] get_Capsules() { }

	public int get_CapsulesCount() { }

	[CompilerGenerated]
	public SkeletonHitBoxSphereDescription[] get_Spheres() { }

	public int get_SpheresCount() { }

	public SkeletonHitBoxCapsuleDescription GetCapsule(int index) { }

	public SkeletonHitBoxSphereDescription GetSphere(int index) { }

}

