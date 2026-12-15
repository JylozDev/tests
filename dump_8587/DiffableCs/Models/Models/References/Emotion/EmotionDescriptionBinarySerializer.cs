namespace Models.References.Emotion;

[Extension]
public static class EmotionDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadEmotionDescription(IBinaryReadStream stream0, ReadOnlyEnum<EmotionBlendTreeDescription> EmotionBlendTreeDescriptionEnum, out EmotionDescription value0) { }

	[Extension]
	public static void WriteEmotionDescription(IBinaryWriteStream stream0, EmotionDescription value) { }

}

