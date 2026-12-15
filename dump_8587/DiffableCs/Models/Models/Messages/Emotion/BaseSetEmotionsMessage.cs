namespace Models.Messages.Emotion;

public abstract class BaseSetEmotionsMessage : Message
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EmotionSlotDescription, IPrimitiveData`1<EmotionDescription>> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<EmotionDescription> <.ctor>b__2_0(EmotionSlotDescription _) { }

	}

	private readonly ReferenceMapData<EmotionSlotDescription, IPrimitiveData`1<EmotionDescription>> _emotions; //Field offset: 0x20

	protected BaseSetEmotionsMessage(IReadOnlyDictionary<EmotionSlotDescription, EmotionDescription> emotions) { }

	protected BaseSetEmotionsMessage() { }

	public EmotionDescription GetSlotEmotion(EmotionSlotDescription slot) { }

}

