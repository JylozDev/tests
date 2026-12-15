namespace Game.Global.UI.SkinCenter;

public sealed class TemporaryCarValue : TemporaryEnumValue<CarDescription>
{
	private readonly CarSlotDescription _slot; //Field offset: 0x30
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x38
	private readonly UnlockedSkinsCategoryPrefsModel<CarDescription> _unlockedSkinsPrefsModel; //Field offset: 0x40

	public virtual CarDescription OriginalValue
	{
		 get { } //Length: 144
	}

	public TemporaryCarValue(CarSlotDescription slot, SkinCenterModel skinCenterModel, UnlockedSkinsCategoryPrefsModel<CarDescription> unlockedSkinsPrefsModel) { }

	protected virtual void ClearNewlyUnlockedCountFor(CarDescription value) { }

	public virtual CarDescription get_OriginalValue() { }

	protected virtual int GetCryptoPriceToBuy(CarDescription selectedCar) { }

	protected virtual int GetImprisonmentYearsRequired(CarDescription value) { }

	public virtual int GetNewlyUnlockedCount() { }

	protected virtual int GetNewlyUnlockedCountFor(CarDescription value) { }

	protected virtual ValueTuple<Int32, Int32> GetParts(CarDescription selectedCar) { }

	protected virtual bool IsOwned(CarDescription selectedCar) { }

	protected virtual void SetValue(CarDescription value) { }

	protected virtual bool TryGetAchievementRequired(CarDescription value, out AchievementDescription achievementDescription) { }

}

