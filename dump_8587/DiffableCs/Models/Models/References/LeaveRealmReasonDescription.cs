namespace Models.References;

public class LeaveRealmReasonDescription : EnumItem
{
	private static readonly Enum<LeaveRealmReasonDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly LeaveRealmReasonDescription <BeforeRealmLifetimeEnded>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly LeaveRealmReasonDescription <AfterRealmLifetimeEnded>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly PrisonEnterTypeDescription <PrisonEnterType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsBeforeRealmLifetimeEnded>k__BackingField; //Field offset: 0x28

	public static LeaveRealmReasonDescription AfterRealmLifetimeEnded
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static LeaveRealmReasonDescription BeforeRealmLifetimeEnded
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<LeaveRealmReasonDescription> Enum
	{
		 get { } //Length: 78
	}

	public bool IsBeforeRealmLifetimeEnded
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PrisonEnterTypeDescription PrisonEnterType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static LeaveRealmReasonDescription() { }

	private LeaveRealmReasonDescription(string id, PrisonEnterTypeDescription prisonEnterType, bool isBeforeRealmLifetimeEnded) { }

	[CompilerGenerated]
	public static LeaveRealmReasonDescription get_AfterRealmLifetimeEnded() { }

	[CompilerGenerated]
	public static LeaveRealmReasonDescription get_BeforeRealmLifetimeEnded() { }

	public static ReadOnlyEnum<LeaveRealmReasonDescription> get_Enum() { }

	[CompilerGenerated]
	public bool get_IsBeforeRealmLifetimeEnded() { }

	[CompilerGenerated]
	public PrisonEnterTypeDescription get_PrisonEnterType() { }

}

