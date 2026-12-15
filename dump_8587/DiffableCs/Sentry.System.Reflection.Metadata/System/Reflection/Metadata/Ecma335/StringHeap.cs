namespace System.Reflection.Metadata.Ecma335;

[Nullable(0)]
[NullableContext(1)]
internal struct StringHeap
{
	private static String[] s_virtualValues; //Field offset: 0x0
	internal readonly MemoryBlock Block; //Field offset: 0x0
	private VirtualHeap _lazyVirtualHeap; //Field offset: 0x10

	internal StringHeap(MemoryBlock block, MetadataKind metadataKind) { }

	[Conditional("DEBUG")]
	private static void AssertFilled() { }

	internal int BinarySearchRaw(String[] asciiKeys, StringHandle rawHandle) { }

	internal bool Equals(StringHandle handle, string value, MetadataStringDecoder utf8Decoder, bool ignoreCase) { }

	internal bool EqualsRaw(StringHandle rawHandle, string asciiString) { }

	internal BlobReader GetBlobReader(StringHandle handle) { }

	internal MemoryBlock GetMemoryBlock(StringHandle handle) { }

	internal StringHandle GetNextHandle(StringHandle handle) { }

	private string GetNonVirtualString(StringHandle handle, MetadataStringDecoder utf8Decoder, Byte[] prefixOpt) { }

	private Byte[] GetNonVirtualStringBytes(StringHandle handle, Byte[] prefix) { }

	private MemoryBlock GetNonVirtualStringMemoryBlock(StringHandle handle) { }

	internal string GetString(StringHandle handle, MetadataStringDecoder utf8Decoder) { }

	private MemoryBlock GetVirtualHandleMemoryBlock(StringHandle handle) { }

	private string GetVirtualHandleString(StringHandle handle, MetadataStringDecoder utf8Decoder) { }

	internal static string GetVirtualString(VirtualIndex index) { }

	internal int IndexOfRaw(int startIndex, char asciiChar) { }

	internal bool StartsWith(StringHandle handle, string value, MetadataStringDecoder utf8Decoder, bool ignoreCase) { }

	internal bool StartsWithRaw(StringHandle rawHandle, string asciiPrefix) { }

	private static MemoryBlock TrimEnd(MemoryBlock block) { }

}

