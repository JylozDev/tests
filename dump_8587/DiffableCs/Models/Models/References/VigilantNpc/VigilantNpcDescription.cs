namespace Models.References.VigilantNpc;

[BinarySerializable]
public class VigilantNpcDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<PhysicsCapsuleDescription> <PhysicsCapsuleFunc>k__BackingField; //Field offset: 0x20

	public PhysicsCapsuleDescription PhysicsCapsule
	{
		 get { } //Length: 37
	}

	public Func<PhysicsCapsuleDescription> PhysicsCapsuleFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VigilantNpcDescription(string id, int index, Func<PhysicsCapsuleDescription> physicsCapsuleFunc) { }

	public PhysicsCapsuleDescription get_PhysicsCapsule() { }

	[CompilerGenerated]
	public Func<PhysicsCapsuleDescription> get_PhysicsCapsuleFunc() { }

}

