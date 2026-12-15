namespace Models.References;

public class UserBattleStateDescription : EnumItem
{
	private static readonly Enum<UserBattleStateDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly UserBattleStateDescription <Joining>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly UserBattleStateDescription <In>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<UserBattleStateDescription> Enum
	{
		 get { } //Length: 78
	}

	public static UserBattleStateDescription In
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UserBattleStateDescription Joining
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static UserBattleStateDescription() { }

	private UserBattleStateDescription(string id) { }

	public static ReadOnlyEnum<UserBattleStateDescription> get_Enum() { }

	[CompilerGenerated]
	public static UserBattleStateDescription get_In() { }

	[CompilerGenerated]
	public static UserBattleStateDescription get_Joining() { }

}

