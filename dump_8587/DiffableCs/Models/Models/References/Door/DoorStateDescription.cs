namespace Models.References.Door;

public class DoorStateDescription : EnumItem
{
	private static readonly Enum<DoorStateDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly DoorStateDescription <OpenedForward>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly DoorStateDescription <OpenedBackward>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly DoorStateDescription <Closed>k__BackingField; //Field offset: 0x18

	public static DoorStateDescription Closed
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<DoorStateDescription> Enum
	{
		 get { } //Length: 78
	}

	public static DoorStateDescription OpenedBackward
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static DoorStateDescription OpenedForward
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static DoorStateDescription() { }

	private DoorStateDescription(string id) { }

	[CompilerGenerated]
	public static DoorStateDescription get_Closed() { }

	public static ReadOnlyEnum<DoorStateDescription> get_Enum() { }

	[CompilerGenerated]
	public static DoorStateDescription get_OpenedBackward() { }

	[CompilerGenerated]
	public static DoorStateDescription get_OpenedForward() { }

}

