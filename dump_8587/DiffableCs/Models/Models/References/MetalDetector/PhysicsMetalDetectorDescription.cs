namespace Models.References.MetalDetector;

[BinarySerializable]
public class PhysicsMetalDetectorDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Vector3 <DetectAreaSize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<PhysicBoxDescription> <Colliders>k__BackingField; //Field offset: 0x30

	public IReadOnlyList<PhysicBoxDescription> Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 DetectAreaSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public PhysicsMetalDetectorDescription(string id, int index, Vector3 detectAreaSize, IReadOnlyList<PhysicBoxDescription> colliders) { }

	[CompilerGenerated]
	public IReadOnlyList<PhysicBoxDescription> get_Colliders() { }

	[CompilerGenerated]
	public Vector3 get_DetectAreaSize() { }

}

