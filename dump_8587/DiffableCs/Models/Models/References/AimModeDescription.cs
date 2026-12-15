namespace Models.References;

public class AimModeDescription : EnumItem
{
	private static readonly Enum<AimModeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly AimModeDescription <ThirdPerson>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly AimModeDescription <FirstPerson>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <ShouldUseLeftShoulderForCameraWhenAiming>k__BackingField; //Field offset: 0x20

	public static AimModeDescription Default
	{
		 get { } //Length: 138
	}

	public static ReadOnlyEnum<AimModeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static AimModeDescription FirstPerson
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public bool ShouldUseLeftShoulderForCameraWhenAiming
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static AimModeDescription ThirdPerson
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static AimModeDescription() { }

	private AimModeDescription(string id, bool shouldUseLeftShoulderForCameraWhenAiming) { }

	public static AimModeDescription get_Default() { }

	public static ReadOnlyEnum<AimModeDescription> get_Enum() { }

	[CompilerGenerated]
	public static AimModeDescription get_FirstPerson() { }

	[CompilerGenerated]
	public bool get_ShouldUseLeftShoulderForCameraWhenAiming() { }

	[CompilerGenerated]
	public static AimModeDescription get_ThirdPerson() { }

}

