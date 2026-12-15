namespace Models.References.Weapon;

[Extension]
public static class WeaponSkinDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadWeaponSkinDescription(IBinaryReadStream stream0, ReadOnlyEnum<WeaponBaseDescription> WeaponBaseDescriptionEnum, out WeaponSkinDescription value0) { }

	[Extension]
	public static void WriteWeaponSkinDescription(IBinaryWriteStream stream0, WeaponSkinDescription value) { }

}

