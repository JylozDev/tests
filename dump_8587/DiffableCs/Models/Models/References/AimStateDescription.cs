namespace Models.References;

public class AimStateDescription : EnumItem
{
	private static readonly Enum<AimStateDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly AimStateDescription <Entering>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly AimStateDescription <Exiting>k__BackingField; //Field offset: 0x10

	public static AimStateDescription Entering
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<AimStateDescription> Enum
	{
		 get { } //Length: 78
	}

	public static AimStateDescription Exiting
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static AimStateDescription() { }

	private AimStateDescription(string id) { }

	[CompilerGenerated]
	public static AimStateDescription get_Entering() { }

	public static ReadOnlyEnum<AimStateDescription> get_Enum() { }

	[CompilerGenerated]
	public static AimStateDescription get_Exiting() { }

}

