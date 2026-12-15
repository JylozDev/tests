namespace Models.References.TimeEffect;

[Extension]
public static class TimeEffectDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadTimeEffectDescription(IBinaryReadStream stream0, ReadOnlyEnum<TimeEffectTypeDescription> TimeEffectTypeDescriptionEnum, out TimeEffectDescription value0) { }

	[Extension]
	public static void WriteTimeEffectDescription(IBinaryWriteStream stream0, TimeEffectDescription value) { }

}

