namespace Models.Messages.ReadyCheck;

public class BecomeRobberReadyCheckMessage : ReadyCheckMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BecomeRobberReadyCheckMessage(PartyReadyCheckStatusDescription status) { }

	public BecomeRobberReadyCheckMessage() { }

	public virtual string get_Type() { }

}

