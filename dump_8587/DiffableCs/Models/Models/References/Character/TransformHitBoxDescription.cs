namespace Models.References.Character;

[BinarySerializable]
public class TransformHitBoxDescription
{
	[CompilerGenerated]
	private readonly TransformHitBoxSphereDescription[] <Spheres>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TransformHitBoxCapsuleDescription[] <Capsules>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TransformHitBoxBoxDescription[] <Boxes>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TransformHitBoxHullDescription[] <Hulls>k__BackingField; //Field offset: 0x28

	public TransformHitBoxBoxDescription[] Boxes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int BoxesCount
	{
		 get { } //Length: 26
	}

	public TransformHitBoxCapsuleDescription[] Capsules
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CapsulesCount
	{
		 get { } //Length: 26
	}

	public TransformHitBoxHullDescription[] Hulls
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int HullsCount
	{
		 get { } //Length: 26
	}

	public TransformHitBoxSphereDescription[] Spheres
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SpheresCount
	{
		 get { } //Length: 26
	}

	public TransformHitBoxDescription(TransformHitBoxSphereDescription[] spheres, TransformHitBoxCapsuleDescription[] capsules, TransformHitBoxBoxDescription[] boxes, TransformHitBoxHullDescription[] hulls) { }

	[CompilerGenerated]
	public TransformHitBoxBoxDescription[] get_Boxes() { }

	public int get_BoxesCount() { }

	[CompilerGenerated]
	public TransformHitBoxCapsuleDescription[] get_Capsules() { }

	public int get_CapsulesCount() { }

	[CompilerGenerated]
	public TransformHitBoxHullDescription[] get_Hulls() { }

	public int get_HullsCount() { }

	[CompilerGenerated]
	public TransformHitBoxSphereDescription[] get_Spheres() { }

	public int get_SpheresCount() { }

	public TransformHitBoxBoxDescription GetBox(int index) { }

	public TransformHitBoxCapsuleDescription GetCapsule(int index) { }

	public TransformHitBoxHullDescription GetHull(int index) { }

	public TransformHitBoxSphereDescription GetSphere(int index) { }

}

