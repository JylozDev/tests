namespace Game.Global.Chat.BlackList;

[DefaultMember("Item")]
public class BlackListModel
{
	private readonly BlacklistData _data; //Field offset: 0x10

	public bool IsMaxCount
	{
		 get { } //Length: 139
	}

	public string Item
	{
		 get { } //Length: 117
	}

	public KeyCollection<Int64, IPrimitiveData<String>> PublicIds
	{
		 get { } //Length: 68
	}

	public BlackListModel(BlacklistData data) { }

	public bool Contains(long publicId) { }

	public bool get_IsMaxCount() { }

	public string get_Item(long publicId) { }

	public KeyCollection<Int64, IPrimitiveData<String>> get_PublicIds() { }

}

