namespace Models.References.Weapon;

[Extension]
public static class WeaponDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadWeaponDescription(IBinaryReadStream stream0, ReadOnlyEnum<AmmoDescription> AmmoDescriptionEnum, ReadOnlyEnum<BattleCharacterAnimatorMaskDescription> BattleCharacterAnimatorMaskDescriptionEnum, ReadOnlyEnum<WeaponAimModeDescription> WeaponAimModeDescriptionEnum, ReadOnlyEnum<WeaponCharacterSpeedDescription> WeaponCharacterSpeedDescriptionEnum, ReadOnlyEnum<WeaponReloadTypeDescription> WeaponReloadTypeDescriptionEnum, ReadOnlyEnum<WeaponShotPatternDescription> WeaponShotPatternDescriptionEnum, ReadOnlyEnum<WeaponSpreadDescription> WeaponSpreadDescriptionEnum, out WeaponDescription value0) { }

	[Extension]
	public static void WriteWeaponDescription(IBinaryWriteStream stream0, WeaponDescription value) { }

}

