namespace Models.References.Grenade.GrenadeDamage;

[Extension]
public static class IGrenadeInstantDamageBinarySerializer
{

	[Extension]
	public static bool TryReadIGrenadeInstantDamage(IBinaryReadStream stream, out IGrenadeInstantDamage value) { }

	[Extension]
	public static void WriteIGrenadeInstantDamage(IBinaryWriteStream stream, IGrenadeInstantDamage value) { }

}

