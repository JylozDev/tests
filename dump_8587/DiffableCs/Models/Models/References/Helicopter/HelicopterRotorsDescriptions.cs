namespace Models.References.Helicopter;

public static class HelicopterRotorsDescriptions
{
	private static readonly Enum<HelicopterRotorsDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly HelicopterRotorsDescription <RomanovR8_1>k__BackingField; //Field offset: 0x8

	public static ReadOnlyEnum<HelicopterRotorsDescription> Enum
	{
		 get { } //Length: 78
	}

	public static HelicopterRotorsDescription RomanovR8_1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static HelicopterRotorsDescriptions() { }

	public static ReadOnlyEnum<HelicopterRotorsDescription> get_Enum() { }

	[CompilerGenerated]
	public static HelicopterRotorsDescription get_RomanovR8_1() { }

	public static HelicopterRotorsDescription New(string id, in Vector3 mainRotorLocalPositionRelativeToPivot) { }

}

