namespace Models.Messages;

public class RenameMessage : Message
{
	private readonly NicknameData _nickname; //Field offset: 0x20

	public string Nickname
	{
		 get { } //Length: 61
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public RenameMessage(string nickname) { }

	public RenameMessage() { }

	public string get_Nickname() { }

	public virtual string get_Type() { }

}

