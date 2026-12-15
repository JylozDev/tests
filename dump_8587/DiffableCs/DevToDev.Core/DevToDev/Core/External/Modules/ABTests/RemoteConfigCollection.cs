namespace DevToDev.Core.External.Modules.ABTests;

[DefaultMember("Item")]
internal class RemoteConfigCollection : IEnumerable
{
	private Dictionary<String, RemoteConfigValue> configData; //Field offset: 0x10

	public RemoteConfigValue Item
	{
		 get { } //Length: 221
	}

	public RemoteConfigCollection(Dictionary<String, RemoteConfigValue> data) { }

	public RemoteConfigValue get_Item(string key) { }

	public override IEnumerator GetEnumerator() { }

	public void Reset() { }

}

