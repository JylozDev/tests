namespace Utils.MeshTransformationTool;

[DefaultMember("Item")]
internal struct UVChannels
{
	public NativeList<T> UV0s; //Field offset: 0x0
	public NativeList<T> UV1s; //Field offset: 0x0
	public NativeList<T> UV2s; //Field offset: 0x0
	public NativeList<T> UV3s; //Field offset: 0x0
	public NativeList<T> UV4s; //Field offset: 0x0
	public NativeList<T> UV5s; //Field offset: 0x0
	public NativeList<T> UV6s; //Field offset: 0x0
	public NativeList<T> UV7s; //Field offset: 0x0

	public NativeList<T> Item
	{
		 get { } //Length: 72
		 set { } //Length: 68
	}

	public NativeList<T> get_Item(int index) { }

	public void Resize(int capacity) { }

	public void set_Item(int index, NativeList<T> value) { }

}

