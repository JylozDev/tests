namespace Models.Messages;

public class ReadyForUpdatesMessage : Message
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ReadyForUpdatesMessage() { }

	public virtual string get_Type() { }

}

