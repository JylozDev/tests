namespace Models.References.Helicopter;

public static class HelicopterWheelsBaseDescriptions
{
	private static readonly Enum<HelicopterWheelsBaseDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly HelicopterWheelsBaseDescription <RomanovR8_1>k__BackingField; //Field offset: 0x8

	public static ReadOnlyEnum<HelicopterWheelsBaseDescription> Enum
	{
		 get { } //Length: 78
	}

	public static HelicopterWheelsBaseDescription RomanovR8_1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static HelicopterWheelsBaseDescriptions() { }

	public static ReadOnlyEnum<HelicopterWheelsBaseDescription> get_Enum() { }

	[CompilerGenerated]
	public static HelicopterWheelsBaseDescription get_RomanovR8_1() { }

	public static HelicopterWheelsBaseDescription New(string id, float offsetFromPivotY, float offsetFromPivotZ, float width, float length) { }

}

