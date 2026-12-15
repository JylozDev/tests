namespace Models.References.MetalDetector;

[BinarySerializable]
public class MetalDetectorDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<PhysicsMetalDetectorDescription> <PhysicsDescriptionFunc>k__BackingField; //Field offset: 0x20

	public PhysicsMetalDetectorDescription PhysicsDescription
	{
		 get { } //Length: 37
	}

	public Func<PhysicsMetalDetectorDescription> PhysicsDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MetalDetectorDescription(string id, int index, Func<PhysicsMetalDetectorDescription> physicsDescriptionFunc) { }

	public PhysicsMetalDetectorDescription get_PhysicsDescription() { }

	[CompilerGenerated]
	public Func<PhysicsMetalDetectorDescription> get_PhysicsDescriptionFunc() { }

}

