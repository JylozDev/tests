namespace Models.ReferencesProject.Descriptions;

public static class ReliableNotificationDescriptions
{
	private static readonly Enum<ReliableNotificationDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly ReliableNotificationDescription <Evicted>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly ReliableNotificationDescription <ClanJoined>k__BackingField; //Field offset: 0x10

	public static ReliableNotificationDescription ClanJoined
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<ReliableNotificationDescription> Enum
	{
		 get { } //Length: 78
	}

	public static ReliableNotificationDescription Evicted
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static ReliableNotificationDescriptions() { }

	[CompilerGenerated]
	public static ReliableNotificationDescription get_ClanJoined() { }

	public static ReadOnlyEnum<ReliableNotificationDescription> get_Enum() { }

	[CompilerGenerated]
	public static ReliableNotificationDescription get_Evicted() { }

	private static ReliableNotificationDescription New(string id, bool isRealmScoped) { }

}

