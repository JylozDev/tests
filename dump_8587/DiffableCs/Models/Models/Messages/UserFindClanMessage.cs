namespace Models.Messages;

public class UserFindClanMessage : Message
{
	private readonly IPrimitiveData<String> _name; //Field offset: 0x20

	public string Name
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UserFindClanMessage(string name) { }

	public UserFindClanMessage() { }

	public string get_Name() { }

	public virtual string get_Type() { }

}

