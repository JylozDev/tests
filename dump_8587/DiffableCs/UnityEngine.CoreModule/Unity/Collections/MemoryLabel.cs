namespace Unity.Collections;

[IsReadOnly]
public struct MemoryLabel
{
	[NativeDisableUnsafePtrRestriction]
	internal readonly IntPtr pointer; //Field offset: 0x0
	internal readonly Allocator allocator; //Field offset: 0x8

	public bool IsCreated
	{
		 get { } //Length: 8
	}

	public MemoryLabel(string areaName, string objectName, Allocator allocator = 4) { }

	public bool get_IsCreated() { }

	private static bool IsNullOrEmpty(string str) { }

	private static bool IsNullOrEmpty__Unmanaged(Byte* name, int nameLen) { }

	public static bool SupportsAllocator(Allocator allocator) { }

}

