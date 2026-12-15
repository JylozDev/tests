namespace Models.Models.Rename;

public class RenameModel
{
	private readonly IPrimitiveData<String> _newNickname; //Field offset: 0x10

	public bool IsActive
	{
		 get { } //Length: 77
	}

	public string Nickname
	{
		 get { } //Length: 70
	}

	public RenameModel(IPrimitiveData<String> newNickname) { }

	public bool get_IsActive() { }

	public string get_Nickname() { }

	public void Set(string nickname) { }

	public void Unset() { }

}

