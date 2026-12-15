namespace CommunityToolkit.HighPerformance.Helpers;

[Extension]
public static class ObjectMarshal
{
	private sealed class RawObjectData
	{
		public byte Data; //Field offset: 0x10

		public RawObjectData() { }

	}


	[NullableContext(1)]
	public static IntPtr DangerousGetObjectDataByteOffset(object obj, ref T data) { }

	[NullableContext(1)]
	public static T DangerousGetObjectDataReferenceAt(object obj, IntPtr offset) { }

	public static T DangerousUnbox(object obj) { }

	[Extension]
	public static bool TryUnbox(object obj, out T value) { }

}

