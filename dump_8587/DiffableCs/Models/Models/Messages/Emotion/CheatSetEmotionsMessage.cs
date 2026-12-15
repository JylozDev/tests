namespace Models.Messages.Emotion;

public class CheatSetEmotionsMessage : BaseSetEmotionsMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetEmotionsMessage(IReadOnlyDictionary<EmotionSlotDescription, EmotionDescription> emotions) { }

	public CheatSetEmotionsMessage() { }

	public virtual string get_Type() { }

}

