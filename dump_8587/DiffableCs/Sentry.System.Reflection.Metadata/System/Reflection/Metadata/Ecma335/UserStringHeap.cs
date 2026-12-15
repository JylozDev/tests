namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct UserStringHeap
{
	internal readonly MemoryBlock Block; //Field offset: 0x0

	public UserStringHeap(MemoryBlock block) { }

	internal UserStringHandle GetNextHandle(UserStringHandle handle) { }

	[NullableContext(1)]
	internal string GetString(UserStringHandle handle) { }

}

