namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DefaultMember("Item")]
internal class ResourcesData
{
	public NativeList<ResourceUnversionedData>[] unversionedData; //Field offset: 0x10
	public NativeList<ResourceVersionedData>[] versionedData; //Field offset: 0x18
	public NativeList<ResourceReaderData>[] readerData; //Field offset: 0x20
	public Int32[] MaxVersions; //Field offset: 0x28
	public Int32[] MaxReaders; //Field offset: 0x30
	public DynamicArray<Name>[] resourceNames; //Field offset: 0x38

	public ResourceVersionedData Item
	{
		 get { } //Length: 354
	}

	public ResourcesData() { }

	private void AllocateAndResizeNativeListIfNeeded(ref NativeList<T>& nativeList, int size, NativeArrayOptions options) { }

	public void Clear() { }

	public void Dispose() { }

	public ResourceVersionedData get_Item(ResourceHandle h) { }

	public int Index(in ResourceHandle h) { }

	public int IndexReader(in ResourceHandle h, int readerID) { }

	public void Initialize(RenderGraphResourceRegistry resources) { }

}

