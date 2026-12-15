namespace Models.References.Radio;

public class RadioStationDescription : EnumItem
{
	private static readonly Enum<RadioStationDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly RadioStationDescription <Station0>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly RadioStationDescription <Station1>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<RadioStationDescription> Enum
	{
		 get { } //Length: 78
	}

	public static RadioStationDescription Station0
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static RadioStationDescription Station1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static RadioStationDescription() { }

	private RadioStationDescription(string id) { }

	public static ReadOnlyEnum<RadioStationDescription> get_Enum() { }

	[CompilerGenerated]
	public static RadioStationDescription get_Station0() { }

	[CompilerGenerated]
	public static RadioStationDescription get_Station1() { }

}

