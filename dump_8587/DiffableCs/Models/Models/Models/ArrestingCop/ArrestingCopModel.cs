namespace Models.Models.ArrestingCop;

public class ArrestingCopModel
{
	private readonly IPrimitiveData<String> _name; //Field offset: 0x10
	private readonly IPrimitiveData<String> _clanTag; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _publicId; //Field offset: 0x20

	public string ClanTag
	{
		 get { } //Length: 70
		 set { } //Length: 12
	}

	public string Name
	{
		 get { } //Length: 70
		 set { } //Length: 12
	}

	public long PublicId
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public ArrestingCopModel(IPrimitiveData<String> name, IPrimitiveData<String> clanTag, IPrimitiveData<Int64> publicId) { }

	public string get_ClanTag() { }

	public string get_Name() { }

	public long get_PublicId() { }

	public void set_ClanTag(string value) { }

	public void set_Name(string value) { }

	public void set_PublicId(long value) { }

}

