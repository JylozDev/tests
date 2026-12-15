namespace AK.Wwise.Unity.WwiseAddressables;

[DefaultMember("Item")]
public class StreamingMediaList
{
	public List<AssetReferenceStreamingMedia> media; //Field offset: 0x10

	public AssetReferenceStreamingMedia Item
	{
		 get { } //Length: 81
		 set { } //Length: 97
	}

	public StreamingMediaList() { }

	public void Add(AssetReferenceStreamingMedia m) { }

	public AssetReferenceStreamingMedia get_Item(int key) { }

	public void set_Item(int key, AssetReferenceStreamingMedia value) { }

}

