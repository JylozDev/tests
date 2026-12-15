namespace Models.Messages.Emotion;

public class BuyEmotionMessage : Message
{
	private readonly IPrimitiveData<EmotionDescription> _emotion; //Field offset: 0x20

	public EmotionDescription Emotion
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BuyEmotionMessage(EmotionDescription emotion) { }

	public BuyEmotionMessage() { }

	public EmotionDescription get_Emotion() { }

	public virtual string get_Type() { }

}

