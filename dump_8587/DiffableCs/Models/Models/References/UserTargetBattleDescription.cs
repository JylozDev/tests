namespace Models.References;

public class UserTargetBattleDescription : EnumItem
{
	private static readonly Enum<UserTargetBattleDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly UserTargetBattleDescription <Hub>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly UserTargetBattleDescription <SelfSettlement>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<UserTargetBattleDescription> Enum
	{
		 get { } //Length: 78
	}

	public static UserTargetBattleDescription Hub
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public bool IsHub
	{
		 get { } //Length: 134
	}

	public bool IsSelfSettlement
	{
		 get { } //Length: 134
	}

	public static UserTargetBattleDescription SelfSettlement
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static UserTargetBattleDescription() { }

	private UserTargetBattleDescription(string id) { }

	public static ReadOnlyEnum<UserTargetBattleDescription> get_Enum() { }

	[CompilerGenerated]
	public static UserTargetBattleDescription get_Hub() { }

	public bool get_IsHub() { }

	public bool get_IsSelfSettlement() { }

	[CompilerGenerated]
	public static UserTargetBattleDescription get_SelfSettlement() { }

}

