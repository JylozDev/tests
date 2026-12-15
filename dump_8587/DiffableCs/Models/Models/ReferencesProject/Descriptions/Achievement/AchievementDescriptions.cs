namespace Models.ReferencesProject.Descriptions.Achievement;

public static class AchievementDescriptions
{
	private static readonly Enum<AchievementDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly AchievementDescription <In60Seconds>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly AchievementDescription <GoldDigger>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly AchievementDescription <UnarmedLaw>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly AchievementDescription <DontTouch>k__BackingField; //Field offset: 0x20

	public static AchievementDescription DontTouch
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<AchievementDescription> Enum
	{
		 get { } //Length: 78
	}

	public static AchievementDescription GoldDigger
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static AchievementDescription In60Seconds
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static AchievementDescription UnarmedLaw
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static AchievementDescriptions() { }

	[CompilerGenerated]
	public static AchievementDescription get_DontTouch() { }

	public static ReadOnlyEnum<AchievementDescription> get_Enum() { }

	[CompilerGenerated]
	public static AchievementDescription get_GoldDigger() { }

	[CompilerGenerated]
	public static AchievementDescription get_In60Seconds() { }

	[CompilerGenerated]
	public static AchievementDescription get_UnarmedLaw() { }

	private static AchievementDescription New(string id, int amountRequired, bool discardedOnRealmLeave, bool isSharedWithPartyMembers, IReadOnlyList<CarDescription> carRewards, IReadOnlyList<HelicopterDescription> helicopterRewards, IReadOnlyList<WeaponSkinDescription> weaponSkinRewards, IReadOnlyList<EmotionDescription> emotionRewards, IReadOnlyList<CharacterBodyDescription> bodyRewards, IReadOnlyList<CharacterFBodyDescription> fBodyRewards, IReadOnlyList<CharacterBagDescription> bagRewards, IReadOnlyList<CharacterMaskDescription> maskRewards, IReadOnlyList<CharacterKeychainDescription> keychainRewards) { }

	private static AchievementDescription New(string id, bool isSharedWithPartyMembers, IReadOnlyList<CarDescription> carRewards, IReadOnlyList<HelicopterDescription> helicopterRewards, IReadOnlyList<WeaponSkinDescription> weaponSkinRewards, IReadOnlyList<EmotionDescription> emotionRewards, IReadOnlyList<CharacterBodyDescription> bodyRewards, IReadOnlyList<CharacterFBodyDescription> fBodyRewards, IReadOnlyList<CharacterBagDescription> bagRewards, IReadOnlyList<CharacterMaskDescription> maskRewards, IReadOnlyList<CharacterKeychainDescription> keychainRewards) { }

}

