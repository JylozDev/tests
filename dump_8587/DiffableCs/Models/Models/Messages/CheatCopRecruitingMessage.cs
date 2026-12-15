namespace Models.Messages;

public class CheatCopRecruitingMessage : Message
{
	private readonly IPrimitiveData<Int32> _recruitIgnoringLimits; //Field offset: 0x20

	public int RecruitIgnoringLimits
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatCopRecruitingMessage(int value) { }

	public CheatCopRecruitingMessage() { }

	public int get_RecruitIgnoringLimits() { }

	public virtual string get_Type() { }

}

