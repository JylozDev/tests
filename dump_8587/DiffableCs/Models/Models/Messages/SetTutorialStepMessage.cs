namespace Models.Messages;

public class SetTutorialStepMessage : Message
{
	private readonly IPrimitiveData<TutorialStepDescription> _step; //Field offset: 0x20

	public TutorialStepDescription Step
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SetTutorialStepMessage(TutorialStepDescription step) { }

	public SetTutorialStepMessage() { }

	public TutorialStepDescription get_Step() { }

	public virtual string get_Type() { }

}

