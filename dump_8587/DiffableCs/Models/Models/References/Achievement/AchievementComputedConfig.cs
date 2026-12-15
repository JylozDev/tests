namespace Models.References.Achievement;

public class AchievementComputedConfig
{
	private readonly Dictionary<IIdentified, AchievementDescription> _achievementsByRewards; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxRequirementInAchievement>k__BackingField; //Field offset: 0x18

	public int MaxRequirementInAchievement
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public AchievementComputedConfig(References references) { }

	private void AddRewards(IReadOnlyList<T> rewards, AchievementDescription achievement) { }

	[CompilerGenerated]
	public int get_MaxRequirementInAchievement() { }

	public bool TryGetAchievementToUnlock(CarDescription reward, out AchievementDescription achievement) { }

	public bool TryGetAchievementToUnlock(HelicopterDescription reward, out AchievementDescription achievement) { }

	public bool TryGetAchievementToUnlock(WeaponSkinDescription reward, out AchievementDescription achievement) { }

	public bool TryGetAchievementToUnlock(EmotionDescription reward, out AchievementDescription achievement) { }

	public bool TryGetAchievementToUnlock(CharacterBodyDescription reward, out AchievementDescription achievement) { }

	public bool TryGetAchievementToUnlock(CharacterFBodyDescription reward, out AchievementDescription achievement) { }

	public bool TryGetAchievementToUnlock(CharacterBagDescription reward, out AchievementDescription achievement) { }

	public bool TryGetAchievementToUnlock(CharacterMaskDescription reward, out AchievementDescription achievement) { }

	public bool TryGetAchievementToUnlock(CharacterKeychainDescription reward, out AchievementDescription achievement) { }

	private bool TryGetAchievementToUnlockReward(IIdentified reward, out AchievementDescription achievement) { }

}

