namespace Models.ReferencesProject.Descriptions.Helicopter;

public static class HelicopterPhysicsDescriptions
{
	private static readonly Enum<HelicopterPhysicsDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly HelicopterPhysicsDescription <RomanovR22_1>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly HelicopterPhysicsDescription <RomanovR8_1>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<HelicopterPhysicsDescription> Enum
	{
		 get { } //Length: 78
	}

	public static HelicopterPhysicsDescription RomanovR22_1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static HelicopterPhysicsDescription RomanovR8_1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static HelicopterPhysicsDescriptions() { }

	public static ReadOnlyEnum<HelicopterPhysicsDescription> get_Enum() { }

	[CompilerGenerated]
	public static HelicopterPhysicsDescription get_RomanovR22_1() { }

	[CompilerGenerated]
	public static HelicopterPhysicsDescription get_RomanovR8_1() { }

	private static HelicopterPhysicsDescription New(string id, float mass, Vector3 inertiaBoxShapeSize, float centerOfMassOffsetY, float gravity, float maxLinearVelocity) { }

}

