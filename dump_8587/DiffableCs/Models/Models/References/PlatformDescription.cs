namespace Models.References;

public class PlatformDescription : EnumItem
{
	private static readonly Enum<PlatformDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly PlatformDescription <Pc>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly PlatformDescription <Mobile>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<PlatformDescription> Enum
	{
		 get { } //Length: 78
	}

	public static PlatformDescription Mobile
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static PlatformDescription Pc
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static PlatformDescription() { }

	private PlatformDescription(string id) { }

	public static ReadOnlyEnum<PlatformDescription> get_Enum() { }

	[CompilerGenerated]
	public static PlatformDescription get_Mobile() { }

	[CompilerGenerated]
	public static PlatformDescription get_Pc() { }

}

