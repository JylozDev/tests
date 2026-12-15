namespace Models.References.Input;

public class SprintInputDescription : EnumItem
{
	private static readonly Enum<SprintInputDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly SprintInputDescription <Enable>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly SprintInputDescription <Disable>k__BackingField; //Field offset: 0x10

	public static SprintInputDescription Disable
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static SprintInputDescription Enable
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<SprintInputDescription> Enum
	{
		 get { } //Length: 78
	}

	private static SprintInputDescription() { }

	private SprintInputDescription(string id) { }

	[CompilerGenerated]
	public static SprintInputDescription get_Disable() { }

	[CompilerGenerated]
	public static SprintInputDescription get_Enable() { }

	public static ReadOnlyEnum<SprintInputDescription> get_Enum() { }

}

