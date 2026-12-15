namespace Game.Global.UI.SkinCenter;

public class TemporaryWeaponValue : TemporaryEnumValue<WeaponSkinDescription>
{
	private readonly WeaponBaseDescription _slot; //Field offset: 0x30
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x38
	private readonly UnlockedSkinsCategoryPrefsModel<WeaponSkinDescription> _unlockedSkinsCategoryPrefsModel; //Field offset: 0x40

	public virtual WeaponSkinDescription OriginalValue
	{
		 get { } //Length: 46
	}

	public TemporaryWeaponValue(WeaponBaseDescription slot, SkinCenterModel skinCenterModel, UnlockedSkinsCategoryPrefsModel<WeaponSkinDescription> unlockedSkinsCategoryPrefsModel) { }

	protected virtual void ClearNewlyUnlockedCountFor(WeaponSkinDescription value) { }

	public virtual WeaponSkinDescription get_OriginalValue() { }

	protected virtual int GetCryptoPriceToBuy(WeaponSkinDescription selectedWeapon) { }

	protected virtual int GetImprisonmentYearsRequired(WeaponSkinDescription value) { }

	public virtual int GetNewlyUnlockedCount() { }

	protected virtual int GetNewlyUnlockedCountFor(WeaponSkinDescription value) { }

	protected virtual ValueTuple<Int32, Int32> GetParts(WeaponSkinDescription selectedWeapon) { }

	protected virtual bool IsOwned(WeaponSkinDescription selectedWeapon) { }

	protected virtual void SetValue(WeaponSkinDescription value) { }

	protected virtual bool TryGetAchievementRequired(WeaponSkinDescription value, out AchievementDescription achievementDescription) { }

}

