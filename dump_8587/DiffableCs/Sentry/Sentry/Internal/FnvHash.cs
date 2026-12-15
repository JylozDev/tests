namespace Sentry.Internal;

internal static class FnvHash
{
	private const int Offset = -2128831035; //Field offset: 0x0
	private const int Prime = 16777619; //Field offset: 0x0

	[NullableContext(1)]
	internal static int ComputeHash(string input) { }

}

