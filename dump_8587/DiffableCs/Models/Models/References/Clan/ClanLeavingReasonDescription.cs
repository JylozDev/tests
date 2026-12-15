namespace Models.References.Clan;

public class ClanLeavingReasonDescription : EnumItem
{
	private static readonly Enum<ClanLeavingReasonDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly ClanLeavingReasonDescription <Request>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly ClanLeavingReasonDescription <Kicked>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<ClanLeavingReasonDescription> Enum
	{
		 get { } //Length: 78
	}

	public static ClanLeavingReasonDescription Kicked
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ClanLeavingReasonDescription Request
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static ClanLeavingReasonDescription() { }

	private ClanLeavingReasonDescription(string id) { }

	public static ReadOnlyEnum<ClanLeavingReasonDescription> get_Enum() { }

	[CompilerGenerated]
	public static ClanLeavingReasonDescription get_Kicked() { }

	[CompilerGenerated]
	public static ClanLeavingReasonDescription get_Request() { }

}

