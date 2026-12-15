namespace Game.Global.UI.SkinCenter;

public sealed class TemporaryEmotionsValue : TemporaryEnumValue<EmotionDescription>
{
	private readonly EmotionSlotDescription _slot; //Field offset: 0x30
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x38
	private readonly UnlockedSkinsCategoryPrefsModel<EmotionDescription> _unlockedSkinsCategoryPrefsModel; //Field offset: 0x40

	public virtual EmotionDescription OriginalValue
	{
		 get { } //Length: 99
	}

	public TemporaryEmotionsValue(EmotionSlotDescription slot, SkinCenterModel skinCenterModel, UnlockedSkinsCategoryPrefsModel<EmotionDescription> unlockedSkinsCategoryPrefsModel) { }

	protected virtual void ClearNewlyUnlockedCountFor(EmotionDescription value) { }

	public virtual EmotionDescription get_OriginalValue() { }

	protected virtual int GetCryptoPriceToBuy(EmotionDescription emotion) { }

	protected virtual int GetImprisonmentYearsRequired(EmotionDescription value) { }

	public virtual int GetNewlyUnlockedCount() { }

	protected virtual int GetNewlyUnlockedCountFor(EmotionDescription value) { }

	protected virtual ValueTuple<Int32, Int32> GetParts(EmotionDescription selectedEmotion) { }

	protected virtual bool IsOwned(EmotionDescription selectedEmotion) { }

	protected virtual void SetValue(EmotionDescription value) { }

	protected virtual bool TryGetAchievementRequired(EmotionDescription value, out AchievementDescription achievementDescription) { }

}

