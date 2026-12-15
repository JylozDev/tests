namespace DevToDev.Core.Internal.Storages.Entries;

internal class EventEntry : DbModel
{

	public string Code
	{
		 get { } //Length: 63
		 set { } //Length: 136
	}

	public JObject Json
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public long UserId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public EventEntry() { }

	public string get_Code() { }

	public JObject get_Json() { }

	public long get_UserId() { }

	public void set_Code(string value) { }

	public void set_Json(JObject value) { }

	public void set_UserId(long value) { }

}

