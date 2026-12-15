namespace System.Reflection.Internal;

internal static class Hash
{
	internal const int FnvOffsetBias = -2128831035; //Field offset: 0x0
	internal const int FnvPrime = 16777619; //Field offset: 0x0

	internal static int Combine(int newKey, int currentKey) { }

	internal static int Combine(uint newKey, int currentKey) { }

	internal static int Combine(bool newKeyPart, int currentKey) { }

	[NullableContext(1)]
	internal static int GetFNVHashCode(Byte[] data) { }

	internal static int GetFNVHashCode(ImmutableArray<Byte> data) { }

}

