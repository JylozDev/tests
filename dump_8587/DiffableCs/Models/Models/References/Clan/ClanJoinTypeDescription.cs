namespace Models.References.Clan;

public class ClanJoinTypeDescription : EnumItem
{
	private static readonly Enum<ClanJoinTypeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly ClanJoinTypeDescription <Free>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly ClanJoinTypeDescription <Request>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly ClanJoinTypeDescription <Invite>k__BackingField; //Field offset: 0x18

	public static ReadOnlyEnum<ClanJoinTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static ClanJoinTypeDescription Free
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ClanJoinTypeDescription Invite
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ClanJoinTypeDescription Request
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static ClanJoinTypeDescription() { }

	private ClanJoinTypeDescription(string id) { }

	public static ReadOnlyEnum<ClanJoinTypeDescription> get_Enum() { }

	[CompilerGenerated]
	public static ClanJoinTypeDescription get_Free() { }

	[CompilerGenerated]
	public static ClanJoinTypeDescription get_Invite() { }

	[CompilerGenerated]
	public static ClanJoinTypeDescription get_Request() { }

}

