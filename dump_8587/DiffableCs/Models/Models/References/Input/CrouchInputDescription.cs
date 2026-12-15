namespace Models.References.Input;

public class CrouchInputDescription : EnumItem
{
	private static readonly Enum<CrouchInputDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly CrouchInputDescription <Enable>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly CrouchInputDescription <Disable>k__BackingField; //Field offset: 0x10

	public static CrouchInputDescription Disable
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static CrouchInputDescription Enable
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<CrouchInputDescription> Enum
	{
		 get { } //Length: 78
	}

	private static CrouchInputDescription() { }

	private CrouchInputDescription(string id) { }

	[CompilerGenerated]
	public static CrouchInputDescription get_Disable() { }

	[CompilerGenerated]
	public static CrouchInputDescription get_Enable() { }

	public static ReadOnlyEnum<CrouchInputDescription> get_Enum() { }

}

