namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterChassisDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <FrictionAcceleration>k__BackingField; //Field offset: 0x20

	public float FrictionAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public HelicopterChassisDescription(string id, int index, float frictionAcceleration) { }

	[CompilerGenerated]
	public float get_FrictionAcceleration() { }

}

