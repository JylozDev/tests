namespace Models.Utils.Extensions;

public static class EmotionsExtensions
{

	public static void CalculateEmotionDuration(EmotionDescription emotion, CharacterSexDescription sex, ContentCacheModel contentCacheModel, out long preCastDuration, out long castDuration) { }

	public static void ClearDurationRuntimeData(EmotionModel emotionModel) { }

	public static void ClearEmotion(EmotionModel emotionModel) { }

	public static bool IsActive(EmotionModel emotionModel) { }

	public static bool IsEmotionAvailable(EmotionDescription emotion, IOwnedItemsModel<EmotionDescription> ownedEmotions) { }

	public static void RecalculateDurationRuntimeData(EmotionModel emotionModel, CharacterSexDescription sex, ContentCacheModel contentCacheModel) { }

	public static void StartEmotion(EmotionModel emotionModel, long now, EmotionDescription emotion, CharacterSexDescription sex, ContentCacheModel contentCacheModel) { }

}

