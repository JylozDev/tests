namespace Models.References.KinematicObject;

public class KinematicObjectMovementStateDescription : EnumItem
{
	private static readonly Enum<KinematicObjectMovementStateDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly KinematicObjectMovementStateDescription <Point1>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly KinematicObjectMovementStateDescription <Point2>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<KinematicObjectMovementStateDescription> Enum
	{
		 get { } //Length: 78
	}

	public static KinematicObjectMovementStateDescription Point1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static KinematicObjectMovementStateDescription Point2
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static KinematicObjectMovementStateDescription() { }

	private KinematicObjectMovementStateDescription(string id) { }

	public static ReadOnlyEnum<KinematicObjectMovementStateDescription> get_Enum() { }

	[CompilerGenerated]
	public static KinematicObjectMovementStateDescription get_Point1() { }

	[CompilerGenerated]
	public static KinematicObjectMovementStateDescription get_Point2() { }

}

