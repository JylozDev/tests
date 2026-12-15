namespace UnityEngine.ResourceManagement.ResourceProviders;

public class ProviderLoadRequestOptions
{
	internal class SerializationAdatapter : ISerializationAdapter<ProviderLoadRequestOptions>, ISerializationAdapter
	{
		private struct Data
		{
			public bool ignoreFailures; //Field offset: 0x0
			public int requestTimeout; //Field offset: 0x4
			public uint localCachePathOffset; //Field offset: 0x8

		}


		private override IEnumerable<ISerializationAdapter> UnityEngine.ResourceManagement.Util.BinaryStorageBuffer.ISerializationAdapter.Dependencies
		{
			private get { } //Length: 3
		}

		public SerializationAdatapter() { }

		private override object UnityEngine.ResourceManagement.Util.BinaryStorageBuffer.ISerializationAdapter.Deserialize(Reader reader, Type t, uint offset, out uint size) { }

		private override IEnumerable<ISerializationAdapter> UnityEngine.ResourceManagement.Util.BinaryStorageBuffer.ISerializationAdapter.get_Dependencies() { }

		private override uint UnityEngine.ResourceManagement.Util.BinaryStorageBuffer.ISerializationAdapter.Serialize(Writer writer, object val) { }

	}

	[SerializeField]
	private bool m_IgnoreFailures; //Field offset: 0x10
	[SerializeField]
	private int m_WebRequestTimeout; //Field offset: 0x14
	[SerializeField]
	private string m_LocalCachePath; //Field offset: 0x18

	public bool IgnoreFailures
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public string LocalCachePath
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int WebRequestTimeout
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public ProviderLoadRequestOptions() { }

	public ProviderLoadRequestOptions Copy() { }

	public bool get_IgnoreFailures() { }

	public string get_LocalCachePath() { }

	public int get_WebRequestTimeout() { }

	public void set_IgnoreFailures(bool value) { }

	public void set_LocalCachePath(string value) { }

	public void set_WebRequestTimeout(int value) { }

}

