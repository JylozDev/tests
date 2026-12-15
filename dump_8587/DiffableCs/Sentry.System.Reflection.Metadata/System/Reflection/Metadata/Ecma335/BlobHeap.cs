namespace System.Reflection.Metadata.Ecma335;

[Nullable(0)]
[NullableContext(1)]
internal struct BlobHeap
{
	private static Byte[][] s_virtualValues; //Field offset: 0x0
	internal readonly MemoryBlock Block; //Field offset: 0x0
	private VirtualHeap _lazyVirtualHeap; //Field offset: 0x10

	internal BlobHeap(MemoryBlock block, MetadataKind metadataKind) { }

	internal bool DocumentNameEquals(DocumentNameBlobHandle handle, string other, bool ignoreCase) { }

	internal BlobReader GetBlobReader(BlobHandle handle) { }

	internal Byte[] GetBytes(BlobHandle handle) { }

	public string GetDocumentName(DocumentNameBlobHandle handle) { }

	internal MemoryBlock GetMemoryBlock(BlobHandle handle) { }

	internal BlobHandle GetNextHandle(BlobHandle handle) { }

	internal Byte[] GetVirtualBlobBytes(BlobHandle handle, bool unique) { }

	private MemoryBlock GetVirtualHandleMemoryBlock(BlobHandle handle) { }

}

