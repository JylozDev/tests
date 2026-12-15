namespace Models.Models;

public class SetNicknameMessage : Message
{
	private readonly IPrimitiveData<String> _nickname; //Field offset: 0x20

	public string Nickname
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SetNicknameMessage(string nickname) { }

	public SetNicknameMessage() { }

	public string get_Nickname() { }

	public virtual string get_Type() { }

}

