namespace Models.References;

public class LocationEventDescription : EnumItem
{
	private static readonly Enum<LocationEventDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly LocationEventDescription <CargoDelivery>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly LocationEventDescription <TakeCargo>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly LocationEventDescription <UnlockContainer>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <EventTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <PrepareTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <CargoInteractionTime>k__BackingField; //Field offset: 0x30

	public static LocationEventDescription CargoDelivery
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public long CargoInteractionTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static ReadOnlyEnum<LocationEventDescription> Enum
	{
		 get { } //Length: 78
	}

	public long EventTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long PrepareTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static LocationEventDescription TakeCargo
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static LocationEventDescription UnlockContainer
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static LocationEventDescription() { }

	private LocationEventDescription(string id, long eventTime, long prepareTime, long cargoInteractionTime) { }

	[CompilerGenerated]
	public static LocationEventDescription get_CargoDelivery() { }

	[CompilerGenerated]
	public long get_CargoInteractionTime() { }

	public static ReadOnlyEnum<LocationEventDescription> get_Enum() { }

	[CompilerGenerated]
	public long get_EventTime() { }

	[CompilerGenerated]
	public long get_PrepareTime() { }

	[CompilerGenerated]
	public static LocationEventDescription get_TakeCargo() { }

	[CompilerGenerated]
	public static LocationEventDescription get_UnlockContainer() { }

}

