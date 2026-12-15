namespace Models.References.DamageZone;

[Extension]
public static class DamageZoneDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadDamageZoneDescription(IBinaryReadStream stream0, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, out DamageZoneDescription value0) { }

	[Extension]
	public static void WriteDamageZoneDescription(IBinaryWriteStream stream0, DamageZoneDescription value) { }

}

