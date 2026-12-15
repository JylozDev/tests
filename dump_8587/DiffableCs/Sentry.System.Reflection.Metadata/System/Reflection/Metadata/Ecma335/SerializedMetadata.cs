namespace System.Reflection.Metadata.Ecma335;

[Nullable(0)]
[NullableContext(1)]
internal sealed class SerializedMetadata
{
	[Nullable(0)]
	internal readonly ImmutableArray<Int32> StringMap; //Field offset: 0x10
	internal readonly BlobBuilder StringHeap; //Field offset: 0x18
	internal readonly MetadataSizes Sizes; //Field offset: 0x20

	public SerializedMetadata(MetadataSizes sizes, BlobBuilder stringHeap, ImmutableArray<Int32> stringMap) { }

}

