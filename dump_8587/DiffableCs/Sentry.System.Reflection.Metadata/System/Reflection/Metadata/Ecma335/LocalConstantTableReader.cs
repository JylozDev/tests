namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct LocalConstantTableReader
{
	private const int NameOffset = 0; //Field offset: 0x0
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _isStringHeapRefSizeSmall; //Field offset: 0x4
	private readonly bool _isBlobHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _signatureOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal LocalConstantTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	internal StringHandle GetName(LocalConstantHandle handle) { }

	internal BlobHandle GetSignature(LocalConstantHandle handle) { }

}

