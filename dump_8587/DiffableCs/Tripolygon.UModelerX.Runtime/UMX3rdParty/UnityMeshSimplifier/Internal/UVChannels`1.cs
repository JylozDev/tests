namespace UMX3rdParty.UnityMeshSimplifier.Internal;

[DefaultMember("Item")]
internal class UVChannels
{
	private static readonly int UVChannelCount; //Field offset: 0x0
	private ResizableArray<TVec>[] channels; //Field offset: 0x0
	private TVec[][] channelsData; //Field offset: 0x0

	public TVec[][] Data
	{
		 get { } //Length: 271
	}

	public ResizableArray<TVec> Item
	{
		 get { } //Length: 43
		 set { } //Length: 488
	}

	private static UVChannels`1() { }

	public UVChannels`1() { }

	public TVec[][] get_Data() { }

	public ResizableArray<TVec> get_Item(int index) { }

	public void Resize(int capacity, bool trimExess = false) { }

	public void set_Item(int index, ResizableArray<TVec> value) { }

}

