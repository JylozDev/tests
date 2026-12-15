namespace Models.References.Weapon;

[Extension]
public static class WeaponAimModeDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadWeaponAimModeDescription(IBinaryReadStream stream0, ReadOnlyEnum<WeaponAimCameraDescription> WeaponAimCameraDescriptionEnum, out WeaponAimModeDescription value0) { }

	[Extension]
	public static void WriteWeaponAimModeDescription(IBinaryWriteStream stream0, WeaponAimModeDescription value) { }

}

