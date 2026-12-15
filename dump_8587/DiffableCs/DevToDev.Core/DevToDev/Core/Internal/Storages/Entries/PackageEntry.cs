namespace DevToDev.Core.Internal.Storages.Entries;

internal sealed class PackageEntry : DbModel
{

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

	public string Uuid
	{
		 get { } //Length: 63
		 set { } //Length: 136
	}

	public PackageEntry() { }

	public JObject get_Json() { }

	public long get_UserId() { }

	public string get_Uuid() { }

	public void set_Json(JObject value) { }

	public void set_UserId(long value) { }

	public void set_Uuid(string value) { }

	public Package ToPackage() { }

}

