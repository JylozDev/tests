namespace AK.Wwise.Unity.WwiseAddressables;

[DefaultMember("Item")]
public class LocalizedStreamingMediaList
{
	public List<StreamingMediaList> localizedMediaList; //Field offset: 0x10

	public StreamingMediaList Item
	{
		 get { } //Length: 81
		 set { } //Length: 97
	}

	public LocalizedStreamingMediaList() { }

	public void Add(StreamingMediaList mediaList) { }

	public void Add(List<StreamingMediaList> mediaList) { }

	public StreamingMediaList get_Item(int key) { }

	public void set_Item(int key, StreamingMediaList value) { }

}

