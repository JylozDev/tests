namespace Models.References.Weapon;

[Extension]
public static class IWeaponDamageBinarySerializer
{

	[Extension]
	public static bool TryReadIWeaponDamage(IBinaryReadStream stream, out IWeaponDamage value) { }

	[Extension]
	public static void WriteIWeaponDamage(IBinaryWriteStream stream, IWeaponDamage value) { }

}

