namespace Game.Global.UI.SkinCenter;

public sealed class TemporaryHelicopterValue : TemporaryEnumValue<HelicopterDescription>
{
	private readonly HelicopterSlotDescription _slot; //Field offset: 0x30
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x38
	private readonly UnlockedSkinsCategoryPrefsModel<HelicopterDescription> _unlockedSkinsPrefsModel; //Field offset: 0x40

	public virtual HelicopterDescription OriginalValue
	{
		 get { } //Length: 144
	}

	public TemporaryHelicopterValue(HelicopterSlotDescription slot, SkinCenterModel skinCenterModel, UnlockedSkinsCategoryPrefsModel<HelicopterDescription> unlockedSkinsPrefsModel) { }

	protected virtual void ClearNewlyUnlockedCountFor(HelicopterDescription value) { }

	public virtual HelicopterDescription get_OriginalValue() { }

	protected virtual int GetCryptoPriceToBuy(HelicopterDescription selectedHelicopter) { }

	protected virtual int GetImprisonmentYearsRequired(HelicopterDescription value) { }

	public virtual int GetNewlyUnlockedCount() { }

	protected virtual int GetNewlyUnlockedCountFor(HelicopterDescription value) { }

	protected virtual ValueTuple<Int32, Int32> GetParts(HelicopterDescription selectedHelicopter) { }

	protected virtual bool IsOwned(HelicopterDescription selectedHelicopter) { }

	protected virtual void SetValue(HelicopterDescription value) { }

	protected virtual bool TryGetAchievementRequired(HelicopterDescription value, out AchievementDescription achievementDescription) { }

}

