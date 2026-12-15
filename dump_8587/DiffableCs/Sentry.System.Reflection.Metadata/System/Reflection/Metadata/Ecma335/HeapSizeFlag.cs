namespace System.Reflection.Metadata.Ecma335;

internal enum HeapSizeFlag : byte
{
	StringHeapLarge = 1,
	GuidHeapLarge = 2,
	BlobHeapLarge = 4,
	EncDeltas = 32,
	DeletedMarks = 128,
}

