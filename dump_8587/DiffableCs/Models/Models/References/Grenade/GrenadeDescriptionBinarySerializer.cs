namespace Models.References.Grenade;

[Extension]
public static class GrenadeDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadGrenadeDescription(IBinaryReadStream stream0, ReadOnlyEnum<DamageTypeDescription> DamageTypeDescriptionEnum, out GrenadeDescription value0) { }

	[Extension]
	public static void WriteGrenadeDescription(IBinaryWriteStream stream0, GrenadeDescription value) { }

}

