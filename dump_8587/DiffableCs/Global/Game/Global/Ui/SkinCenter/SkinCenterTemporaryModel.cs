namespace Game.Global.UI.SkinCenter;

public class SkinCenterTemporaryModel
{
	[CompilerGenerated]
	private readonly CharacterTemporaryModel <Character>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CharacterTemporaryVersionModel <CharacterVersion>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<CharacterTabDescription, ITemporaryIdentified> <CharacterSkins>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<CharacterColorTabDescription, ITemporaryIdentified> <CharacterColors>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<CarSlotDescription, TemporaryEnumValue`1<CarDescription>> <CarSkins>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<HelicopterSlotDescription, TemporaryEnumValue`1<HelicopterDescription>> <HelicopterSkins>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<EmotionSlotDescription, TemporaryEnumValue`1<EmotionDescription>> <Emotions>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<WeaponBaseDescription, TemporaryEnumValue`1<WeaponSkinDescription>> <WeaponSkins>k__BackingField; //Field offset: 0x48

	public ReadOnlyDictionaryNonAlloc<CarSlotDescription, TemporaryEnumValue`1<CarDescription>> CarSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterTemporaryModel Character
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlyDictionaryNonAlloc<CharacterColorTabDescription, ITemporaryIdentified> CharacterColors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlyDictionaryNonAlloc<CharacterTabDescription, ITemporaryIdentified> CharacterSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterTemporaryVersionModel CharacterVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlyDictionaryNonAlloc<EmotionSlotDescription, TemporaryEnumValue`1<EmotionDescription>> Emotions
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlyDictionaryNonAlloc<HelicopterSlotDescription, TemporaryEnumValue`1<HelicopterDescription>> HelicopterSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlyDictionaryNonAlloc<WeaponBaseDescription, TemporaryEnumValue`1<WeaponSkinDescription>> WeaponSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinCenterTemporaryModel(SkinCenterModel skinCenterModel, UnlockedSkinsPrefsModel unlockedSkinsPrefsModel) { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<CarSlotDescription, TemporaryEnumValue`1<CarDescription>> get_CarSkins() { }

	[CompilerGenerated]
	public CharacterTemporaryModel get_Character() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<CharacterColorTabDescription, ITemporaryIdentified> get_CharacterColors() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<CharacterTabDescription, ITemporaryIdentified> get_CharacterSkins() { }

	[CompilerGenerated]
	public CharacterTemporaryVersionModel get_CharacterVersion() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<EmotionSlotDescription, TemporaryEnumValue`1<EmotionDescription>> get_Emotions() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<HelicopterSlotDescription, TemporaryEnumValue`1<HelicopterDescription>> get_HelicopterSkins() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<WeaponBaseDescription, TemporaryEnumValue`1<WeaponSkinDescription>> get_WeaponSkins() { }

	public bool HasCarChanges() { }

	public bool HasChanges() { }

	public bool HasCharacterChanges() { }

	public bool HasEmotionsChanges() { }

	public bool HasHelicopterChanges() { }

	public bool HasVehicleChanges() { }

	public bool HasWeaponChanges() { }

	public void RejectCanNotApplyValues() { }

}

