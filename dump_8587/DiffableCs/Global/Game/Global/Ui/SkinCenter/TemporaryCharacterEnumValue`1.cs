namespace Game.Global.UI.SkinCenter;

public sealed class TemporaryCharacterEnumValue : TemporaryEnumValue<T>
{
	private readonly ICustomizationVersionModel _versionModel; //Field offset: 0x0
	private readonly Func<T> _originalValue; //Field offset: 0x0
	private readonly Func<T, Int32> _cryptoPriceValue; //Field offset: 0x0
	private readonly Func<T, Boolean> _isOwnedValue; //Field offset: 0x0
	private readonly Func<T, ValueTuple`2<Int32, Int32>> _partsValue; //Field offset: 0x0
	private readonly Func<T, Int32> _imprisonmentYearsRequired; //Field offset: 0x0
	private readonly UnlockedSkinsCategoryPrefsModel<T> _unlockedSkinsCategoryPrefsModel; //Field offset: 0x0

	public virtual T OriginalValue
	{
		 get { } //Length: 37
	}

	public TemporaryCharacterEnumValue`1(ReadOnlyEnum<T> enum, ICustomizationVersionModel versionModel, Func<T> originalValue, Func<T, Int32> cryptoPriceValue, Func<T, Boolean> isOwnedValue, Func<T, ValueTuple`2<Int32, Int32>> partsValue, Func<T, Int32> imprisonmentYearsRequired, UnlockedSkinsCategoryPrefsModel<T> unlockedSkinsCategoryPrefsModel = null) { }

	protected virtual void ClearNewlyUnlockedCountFor(T value) { }

	public virtual T get_OriginalValue() { }

	protected virtual int GetCryptoPriceToBuy(T value) { }

	protected virtual int GetImprisonmentYearsRequired(T value) { }

	public virtual int GetNewlyUnlockedCount() { }

	protected virtual int GetNewlyUnlockedCountFor(T value) { }

	protected virtual ValueTuple<Int32, Int32> GetParts(T value) { }

	protected virtual bool IsOwned(T value) { }

	protected virtual void SetValue(T value) { }

	protected virtual bool TryGetAchievementRequired(T value, out AchievementDescription achievementDescription) { }

}

