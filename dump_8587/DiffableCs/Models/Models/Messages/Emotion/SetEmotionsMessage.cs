namespace Models.Messages.Emotion;

public class SetEmotionsMessage : BaseSetEmotionsMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SetEmotionsMessage(IReadOnlyDictionary<EmotionSlotDescription, EmotionDescription> emotions) { }

	public SetEmotionsMessage() { }

	public virtual string get_Type() { }

}

