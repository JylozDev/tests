namespace Models.Messages.ReadyCheck;

public class CopRecruitingReadyCheckMessage : ReadyCheckMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CopRecruitingReadyCheckMessage(PartyReadyCheckStatusDescription status) { }

	public CopRecruitingReadyCheckMessage() { }

	public virtual string get_Type() { }

}

