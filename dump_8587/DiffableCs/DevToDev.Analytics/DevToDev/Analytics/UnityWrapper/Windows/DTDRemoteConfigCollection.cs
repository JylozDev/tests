namespace DevToDev.Analytics.UnityWrapper.Windows;

[DefaultMember("Item")]
public class DTDRemoteConfigCollection : IEnumerable
{
	private IDictionary<String, DTDRemoteConfigValue> remoteData; //Field offset: 0x10
	private IDictionary<String, DTDRemoteConfigValue> defaultData; //Field offset: 0x18

	internal IDictionary<String, DTDRemoteConfigValue> data
	{
		internal get { } //Length: 5
	}

	public DTDRemoteConfigValue Item
	{
		 get { } //Length: 319
		 set { } //Length: 107
	}

	internal DTDRemoteConfigCollection() { }

	internal DTDRemoteConfigCollection(IDictionary<String, DTDRemoteConfigValue> data) { }

	private static DTDRemoteConfigSource ConvertSource(ERemoteConfigSource source) { }

	internal IDictionary<String, DTDRemoteConfigValue> get_data() { }

	public DTDRemoteConfigValue get_Item(string key) { }

	public override IEnumerator GetEnumerator() { }

	public bool HasKey(string key) { }

	internal void Reset() { }

	internal void ResetRemoteData() { }

	public void set_Item(string key, DTDRemoteConfigValue value) { }

	internal void SetDefaultData(IDictionary<String, Object> data) { }

	internal void SetRemoteData(IDictionary<String, RemoteConfigValue> data) { }

}

