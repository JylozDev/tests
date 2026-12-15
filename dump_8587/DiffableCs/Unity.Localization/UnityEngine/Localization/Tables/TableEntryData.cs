namespace UnityEngine.Localization.Tables;

internal class TableEntryData
{
	[SerializeField]
	private long m_Id; //Field offset: 0x10
	[SerializeField]
	private string m_Localized; //Field offset: 0x18
	[SerializeField]
	private MetadataCollection m_Metadata; //Field offset: 0x20

	public long Id
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public string Localized
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public MetadataCollection Metadata
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public TableEntryData() { }

	public TableEntryData(long id) { }

	public TableEntryData(long id, string localized) { }

	public long get_Id() { }

	public string get_Localized() { }

	public MetadataCollection get_Metadata() { }

	public void set_Id(long value) { }

	public void set_Localized(string value) { }

	public void set_Metadata(MetadataCollection value) { }

}

